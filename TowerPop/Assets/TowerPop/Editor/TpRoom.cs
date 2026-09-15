// Oda: Tiny Treats "Playful Bedroom" (Isa Lousberg, CC0) modelleriyle sahneye kaydedilir.
// Sahneden yüklendiği için Playworks'te Resources/include gerekmez ve layerMask dolu gelir (gölge verir).
// WorldBuilder sahnede "Room" bulursa kendi yedek odasını kurmaz.
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace TowerPop.EditorTools
{
    public static class TpRoom
    {
        const string Dir = "Assets/TowerPop/Art/Bedroom";
        const float S = 2f; // paket metre ölçeğinde; kule/sandık ölçeğine göre 2 kat.

        static Material main, glass, sheet, poster;

        [MenuItem("Tower Pop/Odayı kur (açık sahneye)")]
        public static void BuildMenu()
        {
            Build();
        }

        public static GameObject Build()
        {
            var old = GameObject.Find(WorldBuilder.SceneRoomName);
            if (old != null) Object.DestroyImmediate(old);
            EnsureMaterials();

            var root = new GameObject(WorldBuilder.SceneRoomName).transform;

            // Zemin: 4×4 karolar, üst yüzü y=0.
            for (int ix = -2; ix <= 2; ix++)
                for (int iz = -2; iz <= 2; iz++)
                    Place(root, "floor_wood", new Vector3(ix * 4f, 0f, iz * 4f), 0f);

            // Arka duvar (z=7). Kulenin arkası düz; sol pencere ve sağdaki raf/poster görünür.
            string[] wall =
            {
                "wall_panelled_straight_blue", "wall_panelled_window_blue_large", "wall_panelled_straight_blue",
                "wall_panelled_straight_blue", "wall_panelled_window_blue_large",
            };
            for (int i = 0; i < wall.Length; i++)
                Place(root, wall[i], new Vector3((i - 2) * 4f, 0f, 7f), 180f);

            // Panellerin üstü: kamera kadrajı 8'in üstünü de görüyor.
            var backdrop = GameObject.CreatePrimitive(PrimitiveType.Cube);
            backdrop.name = "backdrop";
            Object.DestroyImmediate(backdrop.GetComponent<Collider>());
            backdrop.transform.SetParent(root, false);
            backdrop.transform.localPosition = new Vector3(0f, 12f, 7.4f);
            backdrop.transform.localScale = new Vector3(20f, 8f, 0.2f);
            backdrop.GetComponent<MeshRenderer>().sharedMaterial = SolidMaterial("TT_Backdrop", Palette.Wall);

            Place(root, "curtains_yellow", new Vector3(-4f, 7.3f, 6.3f), 180f);
            // Dikey kadrajda arka duvarın yalnızca ±4 birimi görünüyor; raf ve poster içeride.
            Place(root, "wall_shelf_blue", new Vector3(3.3f, 5f, 6.6f), 180f);
            Place(root, "book_stacked", new Vector3(2.6f, 5f, 6.3f), 160f);
            Place(root, "piggybank", new Vector3(4.0f, 5f, 6.3f), 200f);
            Place(root, "poster", new Vector3(3.3f, 7.1f, 6.2f), 180f); // panelin ön yüzü ~6.5'te; daha geride duvara gömülüyor

            // Sol: yatak, komodin, masa lambası.
            Place(root, "bed_blue", new Vector3(-6.2f, 0f, 3f), 0f);
            Place(root, "nightstand_blue", new Vector3(-3.1f, 0f, 6f), 180f);
            Place(root, "lamp_A", new Vector3(-3.1f, 2f, 6.1f), 180f);

            // Sağ: çalışma masası ve sandalye.
            Place(root, "desk_blue", new Vector3(6.2f, 0f, 5.4f), 180f);
            Place(root, "desk_chair_blue", new Vector3(5.8f, 0f, 3.2f), 0f);

            // Sandığın altındaki halı; oyuncaklar sandığın yanlarında, kadrajda görünen şeritte
            // (sandığın önündeki zemin kameradan görünmüyor).
            Place(root, "mat_large", new Vector3(0f, 0f, 0.5f), 0f);
            // Sandık yarı genişliği ~2.1: oyuncaklar onun dışında.
            Place(root, "teddy_bear", new Vector3(3.1f, 0.2f, 2.5f), 210f);
            Place(root, "play_block_A", new Vector3(-3.1f, 0.2f, 2.4f), 15f);
            Place(root, "play_block_C", new Vector3(-3.1f, 1.0f, 2.4f), -10f);
            Place(root, "play_block_E", new Vector3(-3.8f, 0f, 1.2f), 40f);
            Place(root, "rubicks_cube_A", new Vector3(3.3f, 0f, 0.4f), 25f);
            Place(root, "soccer_ball", new Vector3(-3.1f, 0f, -0.4f), 0f);

            Debug.Log("[TowerPop] oda sahneye kuruldu: " + root.childCount + " parça");
            return root.gameObject;
        }

        static Transform Place(Transform parent, string model, Vector3 pos, float yaw)
        {
            var asset = AssetDatabase.LoadAssetAtPath<GameObject>(Dir + "/Models/" + model + ".fbx");
            if (asset == null) { Debug.LogWarning("[TowerPop] model yok: " + model); return null; }
            var go = (GameObject)PrefabUtility.InstantiatePrefab(asset);
            PrefabUtility.UnpackPrefabInstance(go, PrefabUnpackMode.Completely, InteractionMode.AutomatedAction);
            go.name = model;
            var t = go.transform;
            t.SetParent(parent, false);
            t.localPosition = pos;
            t.localRotation = Quaternion.Euler(0f, yaw, 0f) * t.localRotation;
            t.localScale = t.localScale * S;
            foreach (var r in go.GetComponentsInChildren<MeshRenderer>(true))
            {
                var mats = r.sharedMaterials;
                for (int i = 0; i < mats.Length; i++) mats[i] = Remap(mats[i]);
                r.sharedMaterials = mats;
                r.shadowCastingMode = ShadowCastingMode.On;
                r.receiveShadows = true;
            }
            return t;
        }

        static Material Remap(Material source)
        {
            string name = source != null ? source.name : "";
            if (name.Contains("GLASS")) return glass;
            if (name.Contains("bedsheet") || name.Contains("pattern")) return sheet;
            if (name.Contains("poster")) return poster;
            return main;
        }

        static void EnsureMaterials()
        {
            main = TexturedMaterial("TT_Main", "tiny_treats_texture_1", 1024, 0.1f);
            sheet = TexturedMaterial("TT_Bedsheet_Blue", "tiny_treats_bedroom_pattern_blue", 1024, 0.05f);
            poster = TexturedMaterial("TT_Poster", "tiny_treats_poster_texture", 256, 0.1f);
            glass = SolidMaterial("TT_Glass", new Color(0.78f, 0.9f, 1f), 0.85f);
        }

        static Material TexturedMaterial(string name, string texture, int maxSize, float smoothness)
        {
            string texPath = Dir + "/Textures/" + texture + ".png";
            var importer = (TextureImporter)AssetImporter.GetAtPath(texPath);
            if (importer != null && (importer.maxTextureSize != maxSize || !importer.mipmapEnabled))
            {
                importer.maxTextureSize = maxSize;
                importer.mipmapEnabled = true;
                importer.textureCompression = TextureImporterCompression.Compressed;
                importer.SaveAndReimport();
            }
            var mat = LoadOrCreate(name);
            mat.SetTexture("_BaseMap", AssetDatabase.LoadAssetAtPath<Texture2D>(texPath));
            mat.SetColor("_BaseColor", Color.white);
            mat.SetFloat("_Smoothness", smoothness);
            mat.SetFloat("_Metallic", 0f);
            EditorUtility.SetDirty(mat);
            return mat;
        }

        static Material SolidMaterial(string name, Color color, float smoothness = 0.1f)
        {
            var mat = LoadOrCreate(name);
            mat.SetColor("_BaseColor", color);
            mat.SetFloat("_Smoothness", smoothness);
            mat.SetFloat("_Metallic", 0f);
            EditorUtility.SetDirty(mat);
            return mat;
        }

        static Material LoadOrCreate(string name)
        {
            string path = Dir + "/Materials/" + name + ".mat";
            var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (mat != null) return mat;
            System.IO.Directory.CreateDirectory(Dir + "/Materials");
            mat = new Material(Shader.Find("Universal Render Pipeline/Lit")) { name = name };
            AssetDatabase.CreateAsset(mat, path);
            return mat;
        }
    }
}
