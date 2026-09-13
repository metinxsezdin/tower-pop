using TowerPop.Logic;
using UnityEngine;
using UnityEngine.Rendering;

namespace TowerPop
{
    public sealed class World
    {
        public Transform Root;
        public Camera Camera;
        public Light Key;
        public Transform Wobble;
        public ModelSlot Robot;
        public ModelSlot Chest;
        public ModelSlot Lamp;
    }

    public static class WorldBuilder
    {
        public const float MouthY = 1.0f;
        public const float LampBottomY = 7.35f;
        public const float CeilingH = 10f;
        const float LampAnchorY = 9.2f;

        public static World Build(Transform parent)
        {
            var w = new World();
            w.Root = new GameObject("world").transform;
            if (parent != null) w.Root.SetParent(parent, false);

            var camGo = new GameObject("Main Camera");
            camGo.transform.SetParent(w.Root, false);
            camGo.tag = "MainCamera";
            w.Camera = camGo.AddComponent<Camera>();
            w.Camera.fieldOfView = 30f;
            w.Camera.nearClipPlane = 0.3f;
            w.Camera.farClipPlane = 60f;
            w.Camera.clearFlags = CameraClearFlags.SolidColor;
            w.Camera.backgroundColor = Palette.Sky;
            camGo.transform.position = new Vector3(0f, 11.5f, -16f);
            camGo.transform.LookAt(new Vector3(0f, 4.0f, 0.4f));

            w.Key = FindSceneKey();
            if (w.Key == null)
            {
                // Sahnesiz kurulum (testler, editör çekimi): ışığı biz oluştururuz.
                var keyGo = new GameObject(KeyLightName);
                keyGo.transform.SetParent(w.Root, false);
                w.Key = keyGo.AddComponent<Light>();
#if !UNITY_LUNA
                // Playworks'ün Light'ında 'type' yok; export'ta ışık Main.unity'deki Key'den gelir.
                w.Key.type = LightType.Directional;
#endif
            }
            ConfigureKey(w.Key);

            BuildRoom(w.Root);

            w.Chest = Placeholders.Chest(w.Root);
            w.Wobble = Placeholders.Node(w.Root, "wobble", new Vector3(0f, MouthY, 0f), Vector3.zero);
            w.Robot = Placeholders.Robot(w.Wobble);
            w.Lamp = Placeholders.Lamp(w.Root);
            w.Lamp.transform.localPosition = new Vector3(0f, LampAnchorY, 0f);
            return w;
        }

        public const string KeyLightName = "Key";

        /// Sahneye kaydedilmiş (kökte duran) directional Key ışığı. Playworks'te ışık
        /// türü koddan ayarlanamadığı için export bu ışığa dayanır. Dünya kökünün
        /// altındaki ışıklar sayılmaz: tekrar hakkında yok edilecek olanı yakalamayalım.
        static Light FindSceneKey()
        {
            var go = GameObject.Find(KeyLightName);
            if (go == null || go.transform.parent != null) return null;
            return go.GetComponent<Light>();
        }

        public static void ConfigureKey(Light key)
        {
            key.intensity = 1.05f;
            key.color = new Color(1f, 0.96f, 0.9f);
#if !UNITY_LUNA
            // Playworks gölge tipinin runtime'da değişmesini desteklemiyor; export'ta Main.unity'deki Key'in ayarı geçer.
            // Soft. Playworks Runtime Analysis yalnızca tarayıcıda kullanılmış shader varyantlarını export eder;
            // yumuşak gölge toplayıcısı (Internal-ScreenSpaceShadows SubShader 2, PCF_SOFT) hiç kaydedilmezse
            // pakete girmez ve Soft ışıkta render çöker. Runtime Analysis → Shaders → Disable Shader Stripping açık olmalı.
            key.shadows = LightShadows.Soft;
#endif
            key.shadowStrength = 0.55f;
            key.transform.rotation = Quaternion.Euler(48f, -35f, 0f);
        }

        public static TowerView AttachTower(World world, Board board, float h)
        {
            var go = new GameObject("tower");
            go.transform.SetParent(world.Wobble, false);
            var view = go.AddComponent<TowerView>();
            view.Init(board, 0f);
            view.SetHeight(h);
            view.SetYaw(180f);
            return view;
        }

        /// Editör araçlarından çağrılır; sahneye kaydedilir.
        public static void ApplyEnvironment()
        {
            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.6f, 0.64f, 0.72f);
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.Linear;
            RenderSettings.fogColor = Palette.Sky;
            RenderSettings.fogStartDistance = 13f;
            RenderSettings.fogEndDistance = 32f;
        }

        static void BuildRoom(Transform root)
        {
            var room = Placeholders.Node(root, "room", Vector3.zero, Vector3.zero);
            var floorMat = Mats.Solid(Palette.Floor, 0.25f);
            var wallMat = Mats.Solid(Palette.Wall, 0.1f);
            var trimMat = Mats.Solid(Palette.WallTrim, 0.3f);
            var box = ProcMesh.Box(Vector3.one);

            var floor = Placeholders.Part(room, "floor", box, floorMat, new Vector3(0f, -0.1f, 2f), new Vector3(18f, 0.2f, 18f), Vector3.zero);
            floor.GetComponent<MeshRenderer>().shadowCastingMode = ShadowCastingMode.Off;
            Placeholders.Part(room, "wall_back", box, wallMat, new Vector3(0f, 5f, 7f), new Vector3(18f, 10f, 0.2f), Vector3.zero);
            Placeholders.Part(room, "baseboard", box, trimMat, new Vector3(0f, 0.2f, 6.85f), new Vector3(18f, 0.4f, 0.12f), Vector3.zero);

            var window = Placeholders.Window(room);
            window.transform.localPosition = new Vector3(2.6f, 5.4f, 6.85f);
            var shelf = Placeholders.Shelf(room);
            shelf.transform.localPosition = new Vector3(-2.6f, 4.4f, 6.6f);
            var bed = Placeholders.Bed(room);
            bed.transform.localPosition = new Vector3(-3.4f, 0f, 3.2f);
            var teddy = Placeholders.Teddy(room);
            teddy.transform.localPosition = new Vector3(2.9f, 0f, 2.4f);
            teddy.transform.localEulerAngles = new Vector3(0f, 200f, 0f);
            var car = Placeholders.ToyCar(room);
            car.transform.localPosition = new Vector3(-2.2f, 0f, -2.3f);
            car.transform.localEulerAngles = new Vector3(0f, 30f, 0f);
            var stack = Placeholders.BlockStack(room);
            stack.transform.localPosition = new Vector3(2.4f, 0f, -2.0f);
        }
    }
}
