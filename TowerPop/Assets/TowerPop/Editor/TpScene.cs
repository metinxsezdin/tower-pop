//   unity run TowerPop -- -executeMethod TowerPop.EditorTools.TpScene.Create -logFile Logs/scene.log
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace TowerPop.EditorTools
{
    public static class TpScene
    {
        public const string ScenePath = "Assets/TowerPop/Scenes/Main.unity";

        [MenuItem("Tower Pop/Ana sahneyi üret")]
        public static void Create()
        {
            TpSetup.Configure();
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            // Playworks Shader Stripping'i engellemek için Dummy obje (Base Material)
            var dummy2 = GameObject.CreatePrimitive(PrimitiveType.Quad);
            dummy2.name = "Playworks_Shader_Keep2";
            dummy2.GetComponent<MeshRenderer>().sharedMaterial = AssetDatabase.LoadAssetAtPath<Material>(TpSetup.BaseMatPath);
            dummy2.transform.position = new Vector3(0, -1000, 0);
            
            // Sis ve ortam ışığı sahneye yazılır (Playworks: script'ten ayarlama).
            WorldBuilder.ApplyEnvironment();
            TpRoom.Build();
            // Işık sahnede: Playworks'te Light.type koddan ayarlanamıyor.
            var key = new GameObject(WorldBuilder.KeyLightName).AddComponent<Light>();
            key.type = LightType.Directional;
            WorldBuilder.ConfigureKey(key);
            new GameObject("GameRoot").AddComponent<GameRoot>();
            System.IO.Directory.CreateDirectory("Assets/TowerPop/Scenes");
            EditorSceneManager.SaveScene(scene, ScenePath);
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };

            QualitySettings.shadows = ShadowQuality.All;
            QualitySettings.shadowDistance = 30f;
            QualitySettings.shadowResolution = ShadowResolution.Low;
            QualitySettings.shadowCascades = 0;
            QualitySettings.shadowProjection = ShadowProjection.StableFit;
            QualitySettings.shadowNearPlaneOffset = 0f;
            QualitySettings.antiAliasing = 2;
            AssetDatabase.SaveAssets();
            Debug.Log("[TowerPop] ana sahne: " + ScenePath);
        }
    }
}
