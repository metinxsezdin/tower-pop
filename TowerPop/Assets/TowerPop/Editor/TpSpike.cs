using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace TowerPop.EditorTools
{
    public static class TpSpike
    {
        public const string ScenePath = "Assets/TowerPop/Scenes/Spike.unity";

        [MenuItem("Tower Pop/Deneme sahnesini uret")]
        public static void Create()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var cam = new GameObject("Main Camera").AddComponent<Camera>();
            cam.tag = "MainCamera";
            cam.transform.position = new Vector3(0f, 1.2f, -3.5f);
            cam.transform.LookAt(Vector3.zero);
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.78f, 0.84f, 0.92f);
            var light = new GameObject("Key").AddComponent<Light>();
            light.type = LightType.Directional;
            light.shadows = LightShadows.Soft;
            light.transform.rotation = Quaternion.Euler(50f, -30f, 0f);
            new GameObject("SpikeProbe").AddComponent<SpikeProbe>();
            System.IO.Directory.CreateDirectory("Assets/TowerPop/Scenes");
            EditorSceneManager.SaveScene(scene, ScenePath);
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
            Debug.Log("[TowerPop] deneme sahnesi: " + ScenePath);
        }
    }
}
