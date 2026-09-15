#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace TowerPop.EditorTools
{
    /// Tower Pop — URP Pipeline Asset ve Renderer Data yapılandırması.
    /// Playworks URP gölgesini kendi JS motorunda uyguluyor (_SHADOWS_SOFT) ve Renderer Feature
    /// çalıştırmıyor: renderer'a feature eklenmez (ör. Umbra editörde görünür, playable'da görünmez).
    ///   unity run TowerPop -- -executeMethod TowerPop.EditorTools.UrpSetup.EnsureUrpSettings -logFile Logs/urp.log
    public static class UrpSetup
    {
        public const string UrpAssetPath = "Assets/TowerPop/Settings/TowerPop_UrpAsset.asset";
        public const string UrpRendererPath = "Assets/TowerPop/Settings/TowerPop_Renderer.asset";
        const string LitShader = "Universal Render Pipeline/Lit";

        static readonly string[] MaterialPaths =
        {
            "Assets/TowerPop/Resources/Materials/Base.mat",
            "Assets/TowerPop/Resources/Materials/BaseEmissive.mat",
            "Assets/TowerPop/Resources/Materials/Block.mat",
        };

        [MenuItem("Tower Pop/URP Ayarlarını Oluştur")]
        public static void EnsureUrpSettings()
        {
            var urpAsset = AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>(UrpAssetPath);
            if (urpAsset == null)
            {
                System.IO.Directory.CreateDirectory("Assets/TowerPop/Settings");
                var rendererData = ScriptableObject.CreateInstance<UniversalRendererData>();
                rendererData.name = "TowerPop_Renderer";
                AssetDatabase.CreateAsset(rendererData, UrpRendererPath);

                urpAsset = UniversalRenderPipelineAsset.Create(rendererData);
                urpAsset.name = "TowerPop_UrpAsset";
                AssetDatabase.CreateAsset(urpAsset, UrpAssetPath);
            }

            ConfigureShadows(urpAsset);
            RemoveRendererFeatures(urpAsset);

            GraphicsSettings.defaultRenderPipeline = urpAsset;
            int current = QualitySettings.GetQualityLevel();
            for (int i = 0; i < QualitySettings.names.Length; i++)
            {
                QualitySettings.SetQualityLevel(i, false);
                QualitySettings.renderPipeline = urpAsset;
            }
            QualitySettings.SetQualityLevel(current, false);

            ConvertMaterials();
            AssetDatabase.SaveAssets();
            Debug.Log("[TowerPop] URP aktif: ana ışık gölgesi + yumuşak gölge (High), Renderer Feature yok.");
        }

        /// URP 17'de bu alanların public setter'ı yok; serileştirilmiş alanlar üzerinden yazılır.
        static void ConfigureShadows(UniversalRenderPipelineAsset asset)
        {
            var so = new SerializedObject(asset);
            SetInt(so, "m_MainLightRenderingMode", (int)LightRenderingMode.PerPixel);
            SetBool(so, "m_MainLightShadowsSupported", true);
            SetInt(so, "m_MainLightShadowmapResolution", 1024);
            SetFloat(so, "m_ShadowDistance", 30f);
            SetInt(so, "m_ShadowCascadeCount", 1);
            SetBool(so, "m_SoftShadowsSupported", true);
            SetInt(so, "m_SoftShadowQuality", (int)SoftShadowQuality.High);
            so.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(asset);
        }

        static void RemoveRendererFeatures(UniversalRenderPipelineAsset asset)
        {
            var list = new SerializedObject(asset).FindProperty("m_RendererDataList");
            for (int i = 0; list != null && i < list.arraySize; i++)
            {
                var data = list.GetArrayElementAtIndex(i).objectReferenceValue as ScriptableRendererData;
                if (data == null || data.rendererFeatures.Count == 0) continue;
                foreach (var feature in data.rendererFeatures)
                {
                    if (feature == null) continue;
                    AssetDatabase.RemoveObjectFromAsset(feature);
                    Object.DestroyImmediate(feature, true);
                }
                var so = new SerializedObject(data);
                so.FindProperty("m_RendererFeatures").ClearArray();
                so.FindProperty("m_RendererFeatureMap").ClearArray();
                so.ApplyModifiedPropertiesWithoutUndo();
                EditorUtility.SetDirty(data);
                Debug.Log("[TowerPop] Renderer Feature'lar kaldırıldı: " + data.name);
            }
        }

        /// Standard → URP/Lit. Aynı adlı özellikler (_BumpMap, _EmissionColor, _Metallic) shader
        /// değişince korunur; _Color ve _Glossiness'in URP karşılıkları elle taşınır.
        static void ConvertMaterials()
        {
            var lit = Shader.Find(LitShader);
            if (lit == null) { Debug.LogError("[TowerPop] " + LitShader + " bulunamadı"); return; }
            foreach (var path in MaterialPaths)
            {
                var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
                if (mat == null || mat.shader == lit) continue;

                Color color = mat.HasProperty("_Color") ? mat.GetColor("_Color") : Color.white;
                float smoothness = mat.HasProperty("_Glossiness") ? mat.GetFloat("_Glossiness") : 0.5f;
                bool emission = mat.IsKeywordEnabled("_EMISSION");
                bool normalMap = mat.HasProperty("_BumpMap") && mat.GetTexture("_BumpMap") != null;

                mat.shader = lit;
                mat.SetColor("_BaseColor", color);
                mat.SetFloat("_Smoothness", smoothness);
                if (normalMap) mat.EnableKeyword("_NORMALMAP");
                if (emission)
                {
                    mat.EnableKeyword("_EMISSION");
                    mat.globalIlluminationFlags = MaterialGlobalIlluminationFlags.None;
                }
                EditorUtility.SetDirty(mat);
                Debug.Log("[TowerPop] URP/Lit: " + path);
            }
        }

        static void SetBool(SerializedObject so, string name, bool value)
        {
            var p = so.FindProperty(name);
            if (p == null) { Debug.LogWarning("[TowerPop] URP alanı yok: " + name); return; }
            p.boolValue = value;
        }

        static void SetInt(SerializedObject so, string name, int value)
        {
            var p = so.FindProperty(name);
            if (p == null) { Debug.LogWarning("[TowerPop] URP alanı yok: " + name); return; }
            p.intValue = value;
        }

        static void SetFloat(SerializedObject so, string name, float value)
        {
            var p = so.FindProperty(name);
            if (p == null) { Debug.LogWarning("[TowerPop] URP alanı yok: " + name); return; }
            p.floatValue = value;
        }
    }
}
#endif
