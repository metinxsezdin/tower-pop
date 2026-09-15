// Tower Pop — proje ayarlari. Batchmode:
//   unity run TowerPop -- -executeMethod TowerPop.EditorTools.TpSetup.Configure -logFile Logs/setup.log
using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEngine;

namespace TowerPop.EditorTools
{
    public static class TpSetup
    {
        public const string BaseMatPath = "Assets/TowerPop/Resources/Materials/Base.mat";

        [MenuItem("Tower Pop/Projeyi ayarla")]
        public static void Configure()
        {
            PlayerSettings.companyName = "Playable Demos";
            PlayerSettings.productName = "Tower Pop";
            PlayerSettings.colorSpace = ColorSpace.Linear;

            var webgl = NamedBuildTarget.WebGL;
            PlayerSettings.SetScriptingBackend(webgl, ScriptingImplementation.IL2CPP);
            PlayerSettings.SetManagedStrippingLevel(webgl, ManagedStrippingLevel.High);
            PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Gzip;
            PlayerSettings.WebGL.dataCaching = false;
            PlayerSettings.WebGL.exceptionSupport = WebGLExceptionSupport.None;
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.Portrait;
            PlayerSettings.stripUnusedMeshComponents = true;
            Physics.simulationMode = SimulationMode.Script;
            SetLegacyInput();
            SetShaderStripping();
            SetShadowmaskMode();

            EnsureBaseMaterial();
            UrpSetup.EnsureUrpSettings();
            AssetDatabase.SaveAssets();
            Debug.Log("[TowerPop] proje ayarlari yazildi.");
        }

        /// Playworks UnityEngine.Input'u destekler; yeni Input System'e güvenmiyoruz.
        static void SetLegacyInput()
        {
            var assets = AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/ProjectSettings.asset");
            if (assets == null || assets.Length == 0) return;
            var so = new SerializedObject(assets[0]);
            var prop = so.FindProperty("activeInputHandler");
            if (prop == null || prop.intValue == 0) return;
            prop.intValue = 0;
            so.ApplyModifiedProperties();
            Debug.Log("[TowerPop] Active Input Handling = Input Manager (Old).");
        }

        /// Playworks LP1001: sahnede sis var (ApplyEnvironment). Otomatik stripping sis ve
        /// lightmap varyantlarını atabilir; ikisini Custom yapıp bütün modları tutuyoruz.
        static void SetShaderStripping()
        {
            var assets = AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/GraphicsSettings.asset");
            if (assets == null || assets.Length == 0) return;
            var so = new SerializedObject(assets[0]);
            string[] custom = { "m_LightmapStripping", "m_FogStripping" };
            string[] keep =
            {
                "m_LightmapKeepPlain", "m_LightmapKeepDirCombined", "m_LightmapKeepDynamicPlain",
                "m_LightmapKeepDynamicDirCombined", "m_LightmapKeepShadowMask", "m_LightmapKeepSubtractive",
                "m_FogKeepLinear", "m_FogKeepExp", "m_FogKeepExp2",
            };
            foreach (var name in custom)
            {
                var prop = so.FindProperty(name);
                if (prop != null) prop.intValue = 1;
            }
            foreach (var name in keep)
            {
                var prop = so.FindProperty(name);
                if (prop != null) prop.boolValue = true;
            }
            so.ApplyModifiedProperties();
            Debug.Log("[TowerPop] Shader stripping: lightmap ve sis modlari Custom, hepsi dahil.");
        }

        /// Playworks Realtime Shadows dokümanı Quality → Shadowmask Mode = Shadowmask istiyor;
        /// Unity varsayılanı High ve üstünde Distance Shadowmask. Bütün seviyelerde ayarlanır.
        static void SetShadowmaskMode()
        {
            int current = QualitySettings.GetQualityLevel();
            for (int i = 0; i < QualitySettings.names.Length; i++)
            {
                QualitySettings.SetQualityLevel(i, false);
                QualitySettings.shadows = ShadowQuality.All;
                QualitySettings.shadowResolution = ShadowResolution.Low;
                QualitySettings.shadowCascades = 0;
                QualitySettings.shadowProjection = ShadowProjection.StableFit;
                QualitySettings.shadowNearPlaneOffset = 0f;
                QualitySettings.shadowDistance = 30f;
                QualitySettings.shadowmaskMode = ShadowmaskMode.Shadowmask;
            }
            QualitySettings.SetQualityLevel(current, false);
            Debug.Log("[TowerPop] Shadowmask Mode = Shadowmask, Cascades = 0 (bütün kalite seviyeleri).");
        }

        public const string EmissiveMatPath = "Assets/TowerPop/Resources/Materials/BaseEmissive.mat";

        /// Oyun malzemeleri bu asset'lerden klonlanır. Emisyonlu varyant ayrı asset
        /// olmalı: yoksa _EMISSION shader varyantı build'den atılır.
        static void EnsureBaseMaterial()
        {
            Directory.CreateDirectory(Path.GetDirectoryName(BaseMatPath));
            var litShader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
            if (AssetDatabase.LoadAssetAtPath<Material>(BaseMatPath) == null)
            {
                var mat = new Material(litShader) { name = "Base" };
                mat.SetFloat("_Glossiness", 0.6f);
                mat.SetFloat("_Smoothness", 0.6f);
                AssetDatabase.CreateAsset(mat, BaseMatPath);
            }
            else
            {
                var mat = AssetDatabase.LoadAssetAtPath<Material>(BaseMatPath);
                mat.shader = litShader;
            }
            if (AssetDatabase.LoadAssetAtPath<Material>(EmissiveMatPath) == null)
            {
                var emissive = new Material(litShader) { name = "BaseEmissive" };
                emissive.EnableKeyword("_EMISSION");
                emissive.SetColor("_EmissionColor", Color.white);
                emissive.globalIlluminationFlags = MaterialGlobalIlluminationFlags.None;
                AssetDatabase.CreateAsset(emissive, EmissiveMatPath);
            }
            else
            {
                var emissive = AssetDatabase.LoadAssetAtPath<Material>(EmissiveMatPath);
                emissive.shader = litShader;
            }
        }
    }
}
