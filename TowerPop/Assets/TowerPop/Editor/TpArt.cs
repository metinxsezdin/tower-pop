// Sembol normal map atlası (1024×128, 8 hücre) ve Block.mat.
//   unity run TowerPop -- -executeMethod TowerPop.EditorTools.TpArt.Generate -logFile Logs/art.log
using System.IO;
using UnityEditor;
using UnityEngine;

namespace TowerPop.EditorTools
{
    public static class TpArt
    {
        public const string AtlasPath = "Assets/TowerPop/Resources/Textures/symbols_n.png";
        public const string BlockMatPath = "Assets/TowerPop/Resources/Materials/Block.mat";
        const int Cell = 128;
        const int CellCount = 8;
        const float Strength = 3f;

        [MenuItem("Tower Pop/Sembol atlasını üret")]
        public static void Generate()
        {
            // Blok dış yüzü kareden ~1.86× daha geniş; sembolleri o oranda dar
            // çizip yüze gerilince orantılı görünmelerini sağlıyoruz.
            float aspect = WedgeMesh.OuterFaceAspect;

            int w = Cell * CellCount, h = Cell;
            var height = new float[w * h];
            for (int cell = 0; cell < CellCount; cell++)
                for (int y = 0; y < h; y++)
                    for (int x = 0; x < Cell; x++)
                    {
                        float px = (x + 0.5f) / Cell * 2f - 1f;
                        float py = (y + 0.5f) / h * 2f - 1f;
                        float d = Sdf(cell, new Vector2(px * aspect, py));
                        height[y * w + cell * Cell + x] = d >= 1e5f ? 0f : Mathf.SmoothStep(1f, 0f, Mathf.InverseLerp(-0.06f, 0.06f, d));
                    }

            var tex = new Texture2D(w, h, TextureFormat.RGB24, false, true);
            var pixels = new Color[w * h];
            for (int y = 0; y < h; y++)
                for (int x = 0; x < w; x++)
                {
                    float hx = H(height, w, h, x + 1, y) - H(height, w, h, x - 1, y);
                    float hy = H(height, w, h, x, y + 1) - H(height, w, h, x, y - 1);
                    var n = new Vector3(-hx * Strength / aspect, -hy * Strength, 1f).normalized;
                    pixels[y * w + x] = new Color(n.x * 0.5f + 0.5f, n.y * 0.5f + 0.5f, n.z * 0.5f + 0.5f);
                }
            tex.SetPixels(pixels);
            tex.Apply();

            Directory.CreateDirectory(Path.GetDirectoryName(AtlasPath));
            File.WriteAllBytes(AtlasPath, tex.EncodeToPNG());
            Object.DestroyImmediate(tex);
            AssetDatabase.ImportAsset(AtlasPath, ImportAssetOptions.ForceUpdate);

            var importer = (TextureImporter)AssetImporter.GetAtPath(AtlasPath);
            importer.textureType = TextureImporterType.NormalMap;
            importer.wrapMode = TextureWrapMode.Clamp;
            importer.mipmapEnabled = true;
            importer.maxTextureSize = 1024;
            importer.textureCompression = TextureImporterCompression.Compressed;
            importer.SaveAndReimport();

            var normal = AssetDatabase.LoadAssetAtPath<Texture2D>(AtlasPath);
            var mat = AssetDatabase.LoadAssetAtPath<Material>(BlockMatPath);
            var litShader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
            if (mat == null)
            {
                Directory.CreateDirectory(Path.GetDirectoryName(BlockMatPath));
                mat = new Material(litShader) { name = "Block" };
                AssetDatabase.CreateAsset(mat, BlockMatPath);
            }
            mat.shader = litShader;
            mat.SetTexture("_BumpMap", normal);
            mat.SetFloat("_BumpScale", 1f);
            mat.SetFloat("_Glossiness", 0.72f);
            mat.SetFloat("_Smoothness", 0.72f);
            mat.EnableKeyword("_NORMALMAP");
            EditorUtility.SetDirty(mat);
            AssetDatabase.SaveAssets();
            Debug.Log("[TowerPop] sembol atlası ve Block.mat yazıldı.");
        }

        static float H(float[] height, int w, int h, int x, int y)
        {
            x = Mathf.Clamp(x, 0, w - 1);
            y = Mathf.Clamp(y, 0, h - 1);
            return height[y * w + x];
        }

        /// Hücre yerel p ∈ [-1,1]², y yukarı. İçeride negatif. 1e6 = sembol yok.
        static float Sdf(int cell, Vector2 p)
        {
            switch (cell)
            {
                case 0: return Star(p, 0.6f, 0.46f);
                case 1: return Heart(p);
                case 2: return p.magnitude - 0.5f;
                case 3: return Triangle(new Vector2(p.x, p.y + 0.12f), 0.62f);
                case 4: return Box(p, new Vector2(0.4f, 0.4f)) - 0.08f;
                case 6: return Mathf.Min(Box(p, new Vector2(0.58f, 0.07f)), Mathf.Min(Chevron(new Vector2(p.x - 0.42f, p.y)), Chevron(new Vector2(-p.x - 0.42f, p.y))));
                case 7: return Mathf.Min(Mathf.Abs(p.magnitude - 0.46f) - 0.09f, p.magnitude - 0.15f);
                default: return 1e6f;
            }
        }

        static float Box(Vector2 p, Vector2 b)
        {
            var d = new Vector2(Mathf.Abs(p.x) - b.x, Mathf.Abs(p.y) - b.y);
            var o = new Vector2(Mathf.Max(d.x, 0f), Mathf.Max(d.y, 0f));
            return o.magnitude + Mathf.Min(Mathf.Max(d.x, d.y), 0f);
        }

        static float Chevron(Vector2 p)
        {
            p.y = Mathf.Abs(p.y);
            var rotated = new Vector2((p.x + p.y) * 0.7071f, (p.y - p.x) * 0.7071f);
            return Box(rotated - new Vector2(0f, 0.12f), new Vector2(0.06f, 0.18f));
        }

        // Inigo Quilez 2B SDF'leri.
        static float Triangle(Vector2 p, float r)
        {
            const float k = 1.7320508f;
            p.x = Mathf.Abs(p.x) - r;
            p.y = p.y + r / k;
            if (p.x + k * p.y > 0f) p = new Vector2(p.x - k * p.y, -k * p.x - p.y) * 0.5f;
            p.x -= Mathf.Clamp(p.x, -2f * r, 0f);
            return -p.magnitude * Mathf.Sign(p.y);
        }

        static float Star(Vector2 p, float r, float rf)
        {
            var k1 = new Vector2(0.809016994375f, -0.587785252292f);
            var k2 = new Vector2(-k1.x, k1.y);
            p.x = Mathf.Abs(p.x);
            p -= 2f * Mathf.Max(Vector2.Dot(k1, p), 0f) * k1;
            p -= 2f * Mathf.Max(Vector2.Dot(k2, p), 0f) * k2;
            p.x = Mathf.Abs(p.x);
            p.y -= r;
            var ba = rf * new Vector2(-k1.y, k1.x) - new Vector2(0f, 1f);
            float hh = Mathf.Clamp(Vector2.Dot(p, ba) / Vector2.Dot(ba, ba), 0f, r);
            return (p - ba * hh).magnitude * Mathf.Sign(p.y * ba.x - p.x * ba.y);
        }

        static float Heart(Vector2 p)
        {
            p = new Vector2(p.x, p.y + 0.55f) / 1.1f;
            p.x = Mathf.Abs(p.x);
            if (p.y + p.x > 1f) return ((p - new Vector2(0.25f, 0.75f)).magnitude - 0.35355f) * 1.1f;
            float a = (p - new Vector2(0f, 1f)).sqrMagnitude;
            float m = Mathf.Max(p.x + p.y, 0f) * 0.5f;
            float b = (p - new Vector2(m, m)).sqrMagnitude;
            return Mathf.Sqrt(Mathf.Min(a, b)) * Mathf.Sign(p.x - p.y) * 1.1f;
        }
    }
}
