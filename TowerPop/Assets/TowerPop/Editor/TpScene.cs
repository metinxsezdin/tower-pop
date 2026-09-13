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
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            // Sis ve ortam ışığı sahneye yazılır (Playworks: script'ten ayarlama).
            WorldBuilder.ApplyEnvironment();
            // Işık sahnede: Playworks'te Light.type koddan ayarlanamıyor.
            var key = new GameObject(WorldBuilder.KeyLightName).AddComponent<Light>();
            key.type = LightType.Directional;
            WorldBuilder.ConfigureKey(key);
            new GameObject("GameRoot").AddComponent<GameRoot>();
            System.IO.Directory.CreateDirectory("Assets/TowerPop/Scenes");
            EditorSceneManager.SaveScene(scene, ScenePath);
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };

            QualitySettings.shadowDistance = 30f;
            QualitySettings.shadowResolution = ShadowResolution.Medium;
            QualitySettings.shadowCascades = 1;
            QualitySettings.antiAliasing = 2;
            AssetDatabase.SaveAssets();
            Debug.Log("[TowerPop] ana sahne: " + ScenePath);
        }
    }
}
