// Tripo robot modeli (GLB) → sert parçalı rig: body, head (+anten), arm_l, arm_r.
//   unity run TowerPop -- -executeMethod TowerPop.EditorTools.TpRobotImport.Import -logFile Logs/robot.log
// Model skinned değil; RobotRig parçaları pivotları etrafında döndürür. Kollar modelde A-pose'da;
// omuz pivotu etrafında sarkık poza (aşağı) döndürülerek kaydedilir, böylece RobotRig'in açıları
// (sakin 20°, kutlama 160°) yer değiştirmeden aynı anlamı taşır.
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace TowerPop.EditorTools
{
    public static class TpRobotImport
    {
        const string GlbPath = "Assets/glb_models/cute+robot+3d+model.glb";
        const string ModelDir = "Assets/TowerPop/Resources/Models";
        const string TexturePath = "Assets/TowerPop/Resources/Textures/robot_basecolor.jpg";
        const string MaterialPath = "Assets/TowerPop/Resources/Materials/Robot.mat";
        const string InfoPath = "Assets/TowerPop/Runtime/Art/RobotModelInfo.cs";

        // Bu modelin gövde parçasında kollar: bu yükseklik aralığında ve gövde kenarının dışında.
        const float ArmMinY = 0.22f, ArmMaxY = 0.46f, ArmMinAbsX = 0.19f;

        const int Body = 0, Head = 1, ArmL = 2, ArmR = 3;

        [MenuItem("Tower Pop/Robot modelini içe aktar")]
        public static void Import()
        {
            var glb = GlbMesh.Load(GlbPath);
            var P = glb.Positions;
            var comps = glb.Components();
            var inBody = new bool[P.Length];
            foreach (int i in comps[0]) inBody[i] = true;

            // Üçgen başına parça: gövde dışındaki parçalar (kafa, anten) kafaya; gövdede merkez kuralı.
            var part = new int[glb.Indices.Length / 3];
            for (int t = 0; t < part.Length; t++)
            {
                int a = glb.Indices[t * 3], b = glb.Indices[t * 3 + 1], c = glb.Indices[t * 3 + 2];
                if (!inBody[a]) { part[t] = Head; continue; }
                var m = (P[a] + P[b] + P[c]) / 3f;
                bool arm = m.y >= ArmMinY && m.y <= ArmMaxY && Mathf.Abs(m.x) > ArmMinAbsX;
                part[t] = arm ? (m.x < 0f ? ArmL : ArmR) : Body;
            }

            float maxY = float.MinValue, minX = float.MaxValue, maxX = float.MinValue, minZ = float.MaxValue, maxZ = float.MinValue, headMinY = float.MaxValue;
            foreach (var v in P) maxY = Mathf.Max(maxY, v.y);
            foreach (int i in comps[0]) { minX = Mathf.Min(minX, P[i].x); maxX = Mathf.Max(maxX, P[i].x); minZ = Mathf.Min(minZ, P[i].z); maxZ = Mathf.Max(maxZ, P[i].z); }
            for (int c = 1; c < comps.Count; c++) foreach (int i in comps[c]) headMinY = Mathf.Min(headMinY, P[i].y);
            var center = new Vector3((minX + maxX) * 0.5f, 0f, (minZ + maxZ) * 0.5f);
            float s = Placeholders.RobotHeight / maxY;

            // Model uzayında pivotlar.
            var headPivot = new Vector3(center.x, headMinY, center.z);
            Vector3 shoulderL, handL, shoulderR, handR;
            ArmEnds(glb, part, ArmL, out shoulderL, out handL);
            ArmEnds(glb, part, ArmR, out shoulderR, out handR);
            float restL = RestAngle(shoulderL, handL), restR = RestAngle(shoulderR, handR);

            // Model → Unity: pivot'a göre, kollar sarkık poza, z aynası (ön kameraya), ölçek.
            System.Func<Vector3, Vector3, float, Vector3> toUnity = (v, pivot, rest) =>
            {
                var q = RotateZ(v - pivot, -rest);
                return new Vector3(q.x * s, q.y * s, -q.z * s);
            };
            System.Func<Vector3, float, Vector3> normal = (n, rest) => { var q = RotateZ(n, -rest); return new Vector3(q.x, q.y, -q.z); };
            System.Func<Vector3, Vector3> pivotUnity = v => new Vector3((v.x - center.x) * s, v.y * s, -(v.z - center.z) * s);

            Directory.CreateDirectory(ModelDir);
            var meshes = new[]
            {
                glb.Build("RobotBody", t => part[t / 3] == Body, v => toUnity(v, center, 0f), n => normal(n, 0f), true),
                glb.Build("RobotHead", t => part[t / 3] == Head, v => toUnity(v, headPivot, 0f), n => normal(n, 0f), true),
                glb.Build("RobotArmL", t => part[t / 3] == ArmL, v => toUnity(v, shoulderL, restL), n => normal(n, restL), true),
                glb.Build("RobotArmR", t => part[t / 3] == ArmR, v => toUnity(v, shoulderR, restR), n => normal(n, restR), true),
            };
            foreach (var mesh in meshes)
            {
                string path = ModelDir + "/" + mesh.name + ".asset";
                if (AssetDatabase.LoadAssetAtPath<Mesh>(path) != null) AssetDatabase.DeleteAsset(path);
                AssetDatabase.CreateAsset(mesh, path);
            }

            File.WriteAllBytes(TexturePath, glb.Image);
            AssetDatabase.ImportAsset(TexturePath, ImportAssetOptions.ForceUpdate);
            var importer = (TextureImporter)AssetImporter.GetAtPath(TexturePath);
            importer.sRGBTexture = true;
            importer.mipmapEnabled = true;
            importer.maxTextureSize = 1024;
            importer.textureCompression = TextureImporterCompression.Compressed;
            importer.SaveAndReimport();

            var lit = Shader.Find("Universal Render Pipeline/Lit");
            var mat = AssetDatabase.LoadAssetAtPath<Material>(MaterialPath);
            if (mat == null) { mat = new Material(lit) { name = "Robot" }; AssetDatabase.CreateAsset(mat, MaterialPath); }
            mat.shader = lit;
            mat.SetTexture("_BaseMap", AssetDatabase.LoadAssetAtPath<Texture2D>(TexturePath));
            mat.SetColor("_BaseColor", Color.white);
            mat.SetFloat("_Smoothness", 0.25f);
            mat.SetFloat("_Metallic", 0f);
            mat.SetFloat("_Cull", 0f);
            mat.doubleSidedGI = true;
            EditorUtility.SetDirty(mat);

            var ci = CultureInfo.InvariantCulture;
            System.Func<Vector3, string> vec = v => string.Format(ci, "new Vector3({0}f, {1}f, {2}f)", v.x.ToString("0.####", ci), v.y.ToString("0.####", ci), v.z.ToString("0.####", ci));
            File.WriteAllText(InfoPath,
                "using UnityEngine;\n\nnamespace TowerPop\n{\n    /// TpRobotImport tarafından üretilir; elle düzenleme.\n" +
                "    public static class RobotModelInfo\n    {\n" +
                "        /// Parça pivotları, robot rig uzayında (ayak tabanı merkezi = 0). Mesh'ler bu noktalara göre.\n" +
                "        public static readonly Vector3 HeadPivot = " + vec(pivotUnity(headPivot)) + ";\n" +
                "        public static readonly Vector3 ArmLPivot = " + vec(pivotUnity(shoulderL)) + ";\n" +
                "        public static readonly Vector3 ArmRPivot = " + vec(pivotUnity(shoulderR)) + ";\n" +
                "    }\n}\n");

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log(string.Format(ci, "[TowerPop] robot: ölçek {0:0.###}, kol açıları L {1:0.#}° R {2:0.#}°, köşe body {3} head {4} armL {5} armR {6}",
                s, restL, restR, meshes[0].vertexCount, meshes[1].vertexCount, meshes[2].vertexCount, meshes[3].vertexCount));
        }

        /// Omuz: gövdeye en yakın kol köşeleri; el: en uzak kol köşeleri (ortalamaları).
        static void ArmEnds(GlbMesh glb, int[] part, int which, out Vector3 shoulder, out Vector3 hand)
        {
            var verts = new List<Vector3>();
            for (int t = 0; t < part.Length; t++)
                if (part[t] == which)
                    for (int k = 0; k < 3; k++) verts.Add(glb.Positions[glb.Indices[t * 3 + k]]);
            float inner = float.MaxValue, outer = float.MinValue;
            foreach (var v in verts) { inner = Mathf.Min(inner, Mathf.Abs(v.x)); outer = Mathf.Max(outer, Mathf.Abs(v.x)); }
            shoulder = Mean(verts, v => Mathf.Abs(v.x) < inner + 0.03f);
            hand = Mean(verts, v => Mathf.Abs(v.x) > outer - 0.03f);
        }

        static Vector3 Mean(List<Vector3> verts, System.Func<Vector3, bool> pick)
        {
            var sum = Vector3.zero; int n = 0;
            foreach (var v in verts) if (pick(v)) { sum += v; n++; }
            return n > 0 ? sum / n : Vector3.zero;
        }

        /// Kolun aşağı yönden (−y) sapma açısı, xy düzleminde (derece; +x yönüne pozitif).
        static float RestAngle(Vector3 shoulder, Vector3 hand)
        {
            var d = hand - shoulder;
            return Mathf.Atan2(d.x, -d.y) * Mathf.Rad2Deg;
        }

        static Vector3 RotateZ(Vector3 v, float degrees)
        {
            float r = degrees * Mathf.Deg2Rad, c = Mathf.Cos(r), sn = Mathf.Sin(r);
            return new Vector3(v.x * c - v.y * sn, v.x * sn + v.y * c, v.z);
        }
    }
}
