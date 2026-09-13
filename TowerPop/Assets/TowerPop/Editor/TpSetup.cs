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

            EnsureBaseMaterial();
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

        public const string EmissiveMatPath = "Assets/TowerPop/Resources/Materials/BaseEmissive.mat";

        /// Oyun malzemeleri bu asset'lerden klonlanır. Emisyonlu varyant ayrı asset
        /// olmalı: yoksa _EMISSION shader varyantı build'den atılır.
        static void EnsureBaseMaterial()
        {
            Directory.CreateDirectory(Path.GetDirectoryName(BaseMatPath));
            if (AssetDatabase.LoadAssetAtPath<Material>(BaseMatPath) == null)
            {
                var mat = new Material(Shader.Find("Standard")) { name = "Base" };
                mat.SetFloat("_Glossiness", 0.6f);
                AssetDatabase.CreateAsset(mat, BaseMatPath);
            }
            if (AssetDatabase.LoadAssetAtPath<Material>(EmissiveMatPath) == null)
            {
                var emissive = new Material(Shader.Find("Standard")) { name = "BaseEmissive" };
                emissive.EnableKeyword("_EMISSION");
                emissive.SetColor("_EmissionColor", Color.white);
                emissive.globalIlluminationFlags = MaterialGlobalIlluminationFlags.None;
                AssetDatabase.CreateAsset(emissive, EmissiveMatPath);
            }
        }
    }
}
