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
    }

    public static class WorldBuilder
    {
        // Tripo sandığı orantılı ölçeklendi: ağız 1.0 → 2.70 (ön kenar kule sütununun dışında kalsın);
        // kamera aynı miktar (+1.70) yukarı.
        public const float MouthY = 2.70f;
        public const float CeilingH = 10f;
        const float PlatformThickness = 0.14f;
        public const string PlatformName = "platform";

        public static World Build(Transform parent)
        {
            var w = new World();
            w.Root = Objects.Create("world").transform;
            if (parent != null) w.Root.SetParent(parent, false);

            var camGo = Objects.Create("Main Camera");
            camGo.transform.SetParent(w.Root, false);
            camGo.tag = "MainCamera";
            w.Camera = camGo.AddComponent<Camera>();
            w.Camera.fieldOfView = 30f;
            w.Camera.nearClipPlane = 0.3f;
            w.Camera.farClipPlane = 60f;
            w.Camera.clearFlags = CameraClearFlags.SolidColor;
            w.Camera.backgroundColor = Palette.Sky;
            camGo.transform.position = new Vector3(0f, 13.20f, -16f);
            camGo.transform.LookAt(new Vector3(0f, 5.70f, 0.4f));

            w.Key = FindSceneKey();
            if (w.Key == null)
            {
                // Sahnesiz kurulum (testler, editör çekimi): ışığı biz oluştururuz.
                var keyGo = Objects.Create(KeyLightName);
                keyGo.transform.SetParent(w.Root, false);
                w.Key = keyGo.AddComponent<Light>();
#if !UNITY_LUNA
                // Playworks'ün Light'ında 'type' yok; export'ta ışık Main.unity'deki Key'den gelir.
                w.Key.type = LightType.Directional;
#endif
            }
            ConfigureKey(w.Key);

            // Sahnede Tiny Treats odası (TpRoom) varsa yedek odayı kurma.
            if (GameObject.Find(SceneRoomName) == null) BuildRoom(w.Root);

            w.Chest = Placeholders.Chest(w.Root);
            w.Wobble = Placeholders.Node(w.Root, "wobble", new Vector3(0f, MouthY, 0f), Vector3.zero);
            w.Robot = Placeholders.Robot(w.Wobble);
            return w;
        }

        public const string KeyLightName = "Key";
        /// TpRoom'un sahneye kaydettiği oda kökü.
        public const string SceneRoomName = "Room";

        /// Sahneye kaydedilmiş directional Key ışığı. Playworks'te ışık
        /// türü koddan ayarlanamadığı için export bu ışığa dayanır.
        static Light FindSceneKey()
        {
            var lights = Object.FindObjectsOfType<Light>();
            foreach (var l in lights)
            {
                if (l.name == KeyLightName) return l;
            }
            return null;
        }

        public static void ConfigureKey(Light key)
        {
            key.intensity = 1.25f;
            key.color = new Color(1f, 0.96f, 0.9f);
#if !UNITY_LUNA
            // Playworks gölge tipinin runtime'da değişmesini desteklemiyor; export'ta Main.unity'deki Key'in ayarı geçer.
            // URP'nin kendi yumuşak gölgesi (URP asset: Soft Shadows) Playworks'te _SHADOWS_SOFT ile çalışır.
            key.shadows = LightShadows.Soft;
#endif
            key.shadowStrength = 0.85f;
            key.transform.rotation = Quaternion.Euler(48f, -35f, 0f);
        }

        public static TowerView AttachTower(World world, Board board, float h)
        {
            var go = Objects.Create("tower");
            go.transform.SetParent(world.Wobble, false);
            // Robot kulenin boş göbeğinde havada durmasın: tepe halkasının içinde, üst yüzü kule tepesiyle aynı hizada disk.
            // Kule transform'unun çocuğu olduğu için yükseklikle birlikte hareket eder.
            var disc = ProcMesh.Cylinder(TowerGeometry.InnerRadius - 0.03f, PlatformThickness, 32);
            Placeholders.Part(go.transform, PlatformName, disc, Mats.Solid(Palette.ChestTrim, 0.4f),
                new Vector3(0f, -PlatformThickness, 0f), Vector3.one, Vector3.zero);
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
            // Gölgeler (Shadows.None) kapatıldığı için ortam ışığını kısıyoruz ki objelerin kendi N.L (normal) gölgelendirmesi ortaya çıksın.
            // Aksi halde ışık alan ve almayan yüzeyler arasındaki fark çok az oluyor (yıkanmış görüntü).
            RenderSettings.ambientLight = new Color(0.35f, 0.38f, 0.45f);
            RenderSettings.fog = false;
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
            Placeholders.Part(room, "wall_back", box, wallMat, new Vector3(0f, 6f, 7f), new Vector3(18f, 12f, 0.2f), Vector3.zero);
            Placeholders.Part(room, "baseboard", box, trimMat, new Vector3(0f, 0.2f, 6.85f), new Vector3(18f, 0.4f, 0.12f), Vector3.zero);

            var window = Placeholders.Window(room);
            window.transform.localPosition = new Vector3(2.6f, 6.52f, 6.85f);
            var shelf = Placeholders.Shelf(room);
            shelf.transform.localPosition = new Vector3(-2.6f, 5.52f, 6.6f);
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
