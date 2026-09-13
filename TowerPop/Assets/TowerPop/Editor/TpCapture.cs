// Oyun kamerasından 1080×1920 çekim. -nographics OLMADAN koşmalı.
//   unity run TowerPop -- -executeMethod TowerPop.EditorTools.TpCapture.CaptureWorld -logFile Logs/capture.log
// Not: edit mode Camera.Render yönlü ışık gölgesi üretmez (DepoStack PORT.md);
// bu çekim yerleşim/oran/renk içindir.
using System.IO;
using TowerPop.Logic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace TowerPop.EditorTools
{
    public static class TpCapture
    {
        [MenuItem("Tower Pop/Kompozisyon çek")]
        public static void CaptureWorld()
        {
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            WorldBuilder.ApplyEnvironment();
            var world = WorldBuilder.Build(null);
            var board = new Board(new Feeder(5u), 6, 5u);
            board.FillEmpty();
            board.Stabilize();
            var view = WorldBuilder.AttachTower(world, board, 6f);
            PlaceRobot(world, view);
            Render(world.Camera, "Logs/capture-h6.png");

            view.SetHeight(WorldBuilder.CeilingH);
            PlaceRobot(world, view);
            Render(world.Camera, "Logs/capture-h10.png");
            Debug.Log("[TowerPop] çekimler: Logs/capture-h6.png, Logs/capture-h10.png");
        }

        static void PlaceRobot(World world, TowerView view)
        {
            world.Robot.transform.localPosition = new Vector3(0f, TowerGeometry.TopLocalY(view.Height), -0.35f);
        }

        public static void Render(Camera cam, string path)
        {
            const int w = 1080, h = 1920;
            var rt = new RenderTexture(w, h, 24);
            cam.targetTexture = rt;
            cam.aspect = (float)w / h;
            cam.Render();
            RenderTexture.active = rt;
            var tex = new Texture2D(w, h, TextureFormat.RGB24, false);
            tex.ReadPixels(new Rect(0, 0, w, h), 0, 0);
            tex.Apply();
            File.WriteAllBytes(path, tex.EncodeToPNG());
            RenderTexture.active = null;
            cam.targetTexture = null;
            Object.DestroyImmediate(rt);
            Object.DestroyImmediate(tex);
        }
    }
}
