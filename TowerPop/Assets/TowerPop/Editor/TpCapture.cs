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
            TpRoom.Build();
            var world = WorldBuilder.Build(null);
            var board = new Board(new Feeder(5u), 6, 5u);
            board.FillEmpty();
            board.Stabilize();
            var view = WorldBuilder.AttachTower(world, board, 6f);
            PlaceRobot(world, view);
            var ring = new RotateRing(world.Wobble);
            ring.Show();
            ring.Tick(0.4f);
            Render(world.Camera, "Logs/capture-h6.png");

            view.SetHeight(WorldBuilder.CeilingH);
            PlaceRobot(world, view);
            Render(world.Camera, "Logs/capture-h10.png");
            Debug.Log("[TowerPop] çekimler: Logs/capture-h6.png, Logs/capture-h10.png");
        }

        /// Robot yakın çekimi: RobotRig'in kol/kafa açılarıyla üç poz (pivot ve sarkık kol pozu kontrolü).
        [MenuItem("Tower Pop/Robot pozlarını çek")]
        public static void CaptureRobot()
        {
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            WorldBuilder.ApplyEnvironment();
            var world = WorldBuilder.Build(null);
            var robot = world.Robot;
            robot.transform.SetParent(null, false);
            robot.transform.position = new Vector3(0f, 20f, 0f);

            var camGo = new GameObject("robot_cam");
            var cam = camGo.AddComponent<Camera>();
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = Palette.Sky;
            cam.fieldOfView = 30f;
            cam.transform.position = new Vector3(0f, 20.45f, -2.4f);
            cam.transform.LookAt(new Vector3(0f, 20.42f, 0f));

            var head = robot.Part("head");
            var armL = robot.Part("arm_l");
            var armR = robot.Part("arm_r");
            float[] arms = { 20f, 60f, 160f };
            float[] looks = { 0f, -15f, 0f };
            string[] names = { "calm", "worried", "celebrate" };
            for (int i = 0; i < arms.Length; i++)
            {
                armL.localEulerAngles = new Vector3(0f, 0f, -arms[i]);
                armR.localEulerAngles = new Vector3(0f, 0f, arms[i]);
                head.localEulerAngles = new Vector3(looks[i], 0f, 0f);
                Render(cam, "Logs/robot-" + names[i] + ".png");
            }
            Debug.Log("[TowerPop] robot çekimleri: Logs/robot-calm.png, robot-worried.png, robot-celebrate.png");
        }

        /// Rigli robot: dört klibin ortasından yakın çekim (Logs/robot-anim-*.png).
        [MenuItem("Tower Pop/Rigli robot kliplerini çek")]
        public static void CaptureRobotAnims()
        {
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            WorldBuilder.ApplyEnvironment();
            var world = WorldBuilder.Build(null);
            var robot = world.Robot;
            robot.transform.SetParent(null, false);
            robot.transform.position = new Vector3(0f, 20f, 0f);
            var animator = robot.GetComponentInChildren<Animator>();
            if (animator == null) { Debug.LogWarning("[TowerPop] rigli robot yok"); return; }

            var camGo = new GameObject("robot_cam");
            var cam = camGo.AddComponent<Camera>();
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = Palette.Sky;
            cam.fieldOfView = 30f;
            float h = Placeholders.RobotHeight;
            cam.transform.position = new Vector3(0f, 20f + 0.54f * h, -3.1f * h);
            cam.transform.LookAt(new Vector3(0f, 20f + 0.5f * h, 0f));

            var controller = animator.runtimeAnimatorController;
            foreach (var clip in controller.animationClips)
            {
                clip.SampleAnimation(animator.gameObject, clip.length * 0.35f);
                Render(cam, "Logs/robot-anim-" + clip.name + ".png");
            }
            Debug.Log("[TowerPop] rigli robot çekimleri: Logs/robot-anim-*.png");
        }

        static void PlaceRobot(World world, TowerView view)
        {
            world.Robot.transform.localPosition = new Vector3(0f, TowerGeometry.TopLocalY(view.Height), RobotRig.FrontZ);
        }

        public static void Render(Camera cam, string path)
        {
            const int w = 1080, h = 1920;
            var rt = new RenderTexture(w, h, 24);
            cam.targetTexture = rt;
            cam.aspect = (float)w / h;
            cam.Render(); // ısınma: ilk karede shader'lar henüz derlenmemiş (gri çıkıyor)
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
