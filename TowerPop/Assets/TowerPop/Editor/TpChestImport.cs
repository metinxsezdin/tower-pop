// Tripo sandık modeli (GLB) → gövde + kapak mesh'leri, doku, URP/Lit malzeme.
//   unity run TowerPop -- -executeMethod TowerPop.EditorTools.TpChestImport.Import -logFile Logs/chest.log
// GLB tek mesh ama bağlı parçalara ayrık: en büyüğü gövde, gövde tepesinin üstüne uzananlar kapak
// (kapak + kilit), kalanlar menteşe (gövdeye). Kapak modelde açık; menteşe ekseni etrafında kapalı
// poza döndürülür ve pivotu ChestModelInfo.LidPivot'a yazılır (ChestRig 0° kapalı, 110° açık).
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEngine;

namespace TowerPop.EditorTools
{
    public static class TpChestImport
    {
        public const string GlbPath = "Assets/glb_models/wooden+treasure+chest+3d+model.glb";
        const string BodyMeshPath = "Assets/TowerPop/Resources/Models/ChestBody.asset";
        const string LidMeshPath = "Assets/TowerPop/Resources/Models/ChestLid.asset";
        const string TexturePath = "Assets/TowerPop/Resources/Textures/chest_basecolor.jpg";
        const string MaterialPath = "Assets/TowerPop/Resources/Materials/Chest.mat";
        const string InfoPath = "Assets/TowerPop/Runtime/Art/ChestModelInfo.cs";

        [Serializable] class Gltf { public Accessor[] accessors; public BufferView[] bufferViews; public GMesh[] meshes; public GImage[] images; }
        [Serializable] class Accessor { public int bufferView; public int byteOffset; public int componentType; public int count; public string type; }
        [Serializable] class BufferView { public int byteOffset; public int byteLength; }
        [Serializable] class GMesh { public Prim[] primitives; }
        [Serializable] class Prim { public Attr attributes; public int indices; }
        [Serializable] class Attr { public int POSITION = -1; public int NORMAL = -1; public int TEXCOORD_0 = -1; }
        [Serializable] class GImage { public int bufferView; }

        [MenuItem("Tower Pop/Sandık modelini içe aktar")]
        public static void Import()
        {
            byte[] data = File.ReadAllBytes(GlbPath);
            int off = 12, bin = -1;
            Gltf gltf = null;
            while (off < data.Length)
            {
                int len = BitConverter.ToInt32(data, off), kind = BitConverter.ToInt32(data, off + 4);
                off += 8;
                if (kind == 0x4E4F534A) gltf = JsonUtility.FromJson<Gltf>(Encoding.UTF8.GetString(data, off, len));
                else if (kind == 0x004E4942) bin = off;
                off += len;
            }

            var prim = gltf.meshes[0].primitives[0];
            Vector3[] P = ReadVec3(gltf, data, bin, prim.attributes.POSITION);
            Vector3[] N = ReadVec3(gltf, data, bin, prim.attributes.NORMAL);
            Vector2[] UV = ReadVec2(gltf, data, bin, prim.attributes.TEXCOORD_0);
            int[] idx = ReadIndices(gltf, data, bin, prim.indices);

            // Bağlı parçalar: aynı konumdaki köşeler ve üçgenler birleşir.
            var parent = new int[P.Length];
            for (int i = 0; i < P.Length; i++) parent[i] = i;
            var firstAt = new Dictionary<Vector3Int, int>();
            for (int i = 0; i < P.Length; i++)
            {
                var k = new Vector3Int(Mathf.RoundToInt(P[i].x * 10000f), Mathf.RoundToInt(P[i].y * 10000f), Mathf.RoundToInt(P[i].z * 10000f));
                int j;
                if (firstAt.TryGetValue(k, out j)) Union(parent, i, j); else firstAt[k] = i;
            }
            for (int t = 0; t < idx.Length; t += 3) { Union(parent, idx[t], idx[t + 1]); Union(parent, idx[t], idx[t + 2]); }
            var groups = new Dictionary<int, List<int>>();
            for (int i = 0; i < P.Length; i++)
            {
                int r = Find(parent, i);
                List<int> g;
                if (!groups.TryGetValue(r, out g)) groups[r] = g = new List<int>();
                g.Add(i);
            }
            var comps = new List<List<int>>(groups.Values);
            comps.Sort((a, b) => b.Count.CompareTo(a.Count));

            float bodyTop = float.MinValue, minX = float.MaxValue, maxX = float.MinValue, minZ = float.MaxValue, maxZ = float.MinValue;
            foreach (int i in comps[0])
            {
                bodyTop = Mathf.Max(bodyTop, P[i].y);
                minX = Mathf.Min(minX, P[i].x); maxX = Mathf.Max(maxX, P[i].x);
                minZ = Mathf.Min(minZ, P[i].z); maxZ = Mathf.Max(maxZ, P[i].z);
            }
            var isLid = new bool[P.Length];
            float hingeY = 0f, hingeZ = 0f; int hingeCount = 0;
            for (int c = 1; c < comps.Count; c++)
            {
                float lo = float.MaxValue, hi = float.MinValue;
                foreach (int i in comps[c]) { lo = Mathf.Min(lo, P[i].y); hi = Mathf.Max(hi, P[i].y); }
                bool lid = lo > bodyTop - 0.01f && hi > bodyTop + 0.1f;
                foreach (int i in comps[c])
                {
                    isLid[i] = lid;
                    if (!lid) { hingeY += P[i].y; hingeZ += P[i].z; hingeCount++; }
                }
            }
            if (hingeCount == 0) throw new Exception("menteşe parçası bulunamadı");
            hingeY /= hingeCount; hingeZ /= hingeCount;

            float cx = (minX + maxX) * 0.5f, cz = (minZ + maxZ) * 0.5f;
            float s = WorldBuilder.MouthY / bodyTop;
            // glTF sağ elli, önü +z → Unity: z aynalanır, sandığın önü kameraya (-z) bakar.
            Func<Vector3, Vector3> toUnity = v => new Vector3(s * (v.x - cx), s * v.y, -s * (v.z - cz));
            var pivot = new Vector3(0f, s * hingeY, -s * (hingeZ - cz));

            // Kapatma açısı: kapak ağzı gövde ağzının 6 cm altına inmeden dönebildiği en büyük açı.
            float topRel = WorldBuilder.MouthY - pivot.y, theta = 45f;
            for (float d = 45f; d <= 135f; d += 0.5f)
            {
                float rad = d * Mathf.Deg2Rad, cos = Mathf.Cos(rad), sin = Mathf.Sin(rad), minY = float.MaxValue;
                for (int i = 0; i < P.Length; i++)
                {
                    if (!isLid[i]) continue;
                    var q = toUnity(P[i]) - pivot;
                    minY = Mathf.Min(minY, q.y * cos + q.z * sin);
                }
                if (minY >= topRel - 0.06f) theta = d;
            }
            float tc = Mathf.Cos(theta * Mathf.Deg2Rad), ts = Mathf.Sin(theta * Mathf.Deg2Rad);
            Func<Vector3, Vector3> closeLid = q => new Vector3(q.x, q.y * tc + q.z * ts, -q.y * ts + q.z * tc);

            var body = BuildMesh("ChestBody", P, N, UV, idx, isLid, false,
                v => toUnity(v), n => new Vector3(n.x, n.y, -n.z));
            var lidMesh = BuildMesh("ChestLid", P, N, UV, idx, isLid, true,
                v => closeLid(toUnity(v) - pivot), n => closeLid(new Vector3(n.x, n.y, -n.z)));

            Directory.CreateDirectory(Path.GetDirectoryName(BodyMeshPath));
            SaveAsset(body, BodyMeshPath);
            SaveAsset(lidMesh, LidMeshPath);

            var image = gltf.bufferViews[gltf.images[0].bufferView];
            var jpg = new byte[image.byteLength];
            Buffer.BlockCopy(data, bin + image.byteOffset, jpg, 0, image.byteLength);
            Directory.CreateDirectory(Path.GetDirectoryName(TexturePath));
            File.WriteAllBytes(TexturePath, jpg);
            AssetDatabase.ImportAsset(TexturePath, ImportAssetOptions.ForceUpdate);
            var importer = (TextureImporter)AssetImporter.GetAtPath(TexturePath);
            importer.sRGBTexture = true;
            importer.mipmapEnabled = true;
            importer.maxTextureSize = 1024;
            importer.textureCompression = TextureImporterCompression.Compressed;
            importer.SaveAndReimport();

            var mat = AssetDatabase.LoadAssetAtPath<Material>(MaterialPath);
            if (mat == null)
            {
                mat = new Material(Shader.Find("Universal Render Pipeline/Lit")) { name = "Chest" };
                AssetDatabase.CreateAsset(mat, MaterialPath);
            }
            mat.shader = Shader.Find("Universal Render Pipeline/Lit");
            mat.SetTexture("_BaseMap", AssetDatabase.LoadAssetAtPath<Texture2D>(TexturePath));
            mat.SetColor("_BaseColor", Color.white);
            mat.SetFloat("_Smoothness", 0.15f);
            mat.SetFloat("_Metallic", 0f);
            mat.SetFloat("_Cull", 0f); // Tripo malzemesi çift yüzlü.
            mat.doubleSidedGI = true;
            EditorUtility.SetDirty(mat);

            File.WriteAllText(InfoPath, string.Format(CultureInfo.InvariantCulture,
                "using UnityEngine;\n\nnamespace TowerPop\n{{\n    /// TpChestImport tarafından üretilir; elle düzenleme.\n" +
                "    public static class ChestModelInfo\n    {{\n        /// Kapak menteşesi, sandık yerel uzayında. ChestLid mesh'i buna göre, kapalı pozda.\n" +
                "        public static readonly Vector3 LidPivot = new Vector3({0}f, {1}f, {2}f);\n    }}\n}}\n",
                pivot.x.ToString("0.####", CultureInfo.InvariantCulture),
                pivot.y.ToString("0.####", CultureInfo.InvariantCulture),
                pivot.z.ToString("0.####", CultureInfo.InvariantCulture)));

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log(string.Format(CultureInfo.InvariantCulture,
                "[TowerPop] sandık: ölçek {0:0.###}, kapak açısı {1:0.#}°, pivot {2}, gövde {3} köşe, kapak {4} köşe",
                s, theta, pivot, body.vertexCount, lidMesh.vertexCount));
        }

        static Mesh BuildMesh(string name, Vector3[] P, Vector3[] N, Vector2[] UV, int[] idx, bool[] isLid, bool lid,
            Func<Vector3, Vector3> pos, Func<Vector3, Vector3> nrm)
        {
            var map = new Dictionary<int, int>();
            var verts = new List<Vector3>(); var norms = new List<Vector3>(); var uvs = new List<Vector2>();
            var tris = new List<int>();
            Func<int, int> get = i =>
            {
                int m;
                if (map.TryGetValue(i, out m)) return m;
                m = verts.Count; map[i] = m;
                verts.Add(pos(P[i]));
                norms.Add(nrm(N[i]).normalized);
                uvs.Add(new Vector2(UV[i].x, 1f - UV[i].y));
                return m;
            };
            for (int t = 0; t < idx.Length; t += 3)
            {
                if (isLid[idx[t]] != lid) continue;
                // z aynası sarımı ters çevirir.
                int a = get(idx[t]), b = get(idx[t + 1]), c = get(idx[t + 2]);
                tris.Add(a); tris.Add(c); tris.Add(b);
            }
            var mesh = new Mesh { name = name };
            mesh.SetVertices(verts);
            mesh.SetNormals(norms);
            mesh.SetUVs(0, uvs);
            mesh.SetTriangles(tris, 0);
            mesh.RecalculateBounds();
            mesh.RecalculateTangents();
            return mesh;
        }

        static void SaveAsset(Mesh mesh, string path)
        {
            if (AssetDatabase.LoadAssetAtPath<Mesh>(path) != null) AssetDatabase.DeleteAsset(path);
            AssetDatabase.CreateAsset(mesh, path);
        }

        static int Find(int[] p, int x) { while (p[x] != x) { p[x] = p[p[x]]; x = p[x]; } return x; }
        static void Union(int[] p, int a, int b) { a = Find(p, a); b = Find(p, b); if (a != b) p[b] = a; }

        static int Start(Gltf g, int bin, Accessor a) { return bin + g.bufferViews[a.bufferView].byteOffset + a.byteOffset; }

        static Vector3[] ReadVec3(Gltf g, byte[] d, int bin, int accessor)
        {
            var a = g.accessors[accessor]; int o = Start(g, bin, a);
            var r = new Vector3[a.count];
            for (int i = 0; i < a.count; i++, o += 12) r[i] = new Vector3(BitConverter.ToSingle(d, o), BitConverter.ToSingle(d, o + 4), BitConverter.ToSingle(d, o + 8));
            return r;
        }

        static Vector2[] ReadVec2(Gltf g, byte[] d, int bin, int accessor)
        {
            var a = g.accessors[accessor]; int o = Start(g, bin, a);
            var r = new Vector2[a.count];
            for (int i = 0; i < a.count; i++, o += 8) r[i] = new Vector2(BitConverter.ToSingle(d, o), BitConverter.ToSingle(d, o + 4));
            return r;
        }

        static int[] ReadIndices(Gltf g, byte[] d, int bin, int accessor)
        {
            var a = g.accessors[accessor]; int o = Start(g, bin, a);
            var r = new int[a.count];
            for (int i = 0; i < a.count; i++)
            {
                if (a.componentType == 5125) { r[i] = (int)BitConverter.ToUInt32(d, o); o += 4; }
                else if (a.componentType == 5123) { r[i] = BitConverter.ToUInt16(d, o); o += 2; }
                else { r[i] = d[o]; o += 1; }
            }
            return r;
        }
    }
}
