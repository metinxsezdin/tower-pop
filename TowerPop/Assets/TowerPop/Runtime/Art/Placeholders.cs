using UnityEngine;

namespace TowerPop
{
    /// Primitive birleşimi placeholder'lar. Parça adları ModelSlot sözleşmesidir.
    public static class Placeholders
    {
        public const float RobotHeight = 0.83f;
        const float RobotScale = 0.75f;

        static Mesh box, sphere, cylinder, cone, shade;
        static Mesh Box { get { return box != null ? box : (box = ProcMesh.Box(Vector3.one)); } }
        static Mesh Sphere { get { return sphere != null ? sphere : (sphere = ProcMesh.Sphere(0.5f, 18, 12)); } }
        static Mesh Cylinder { get { return cylinder != null ? cylinder : (cylinder = ProcMesh.Cylinder(0.5f, 1f, 16)); } }
        static Mesh Cone { get { return cone != null ? cone : (cone = ProcMesh.Frustum(0.5f, 0f, 1f, 16)); } }
        static Mesh Shade { get { return shade != null ? shade : (shade = ProcMesh.Frustum(0.55f, 0.14f, 0.42f, 20)); } }

        public static Transform Node(Transform parent, string name, Vector3 pos, Vector3 euler)
        {
            var t = new GameObject(name).transform;
            t.SetParent(parent, false);
            t.localPosition = pos;
            t.localEulerAngles = euler;
            return t;
        }

        public static Transform Part(Transform parent, string name, Mesh mesh, Material mat, Vector3 pos, Vector3 scale, Vector3 euler)
        {
            var t = Node(parent, name, pos, euler);
            t.localScale = scale;
            t.gameObject.AddComponent<MeshFilter>().sharedMesh = mesh;
            t.gameObject.AddComponent<MeshRenderer>().sharedMaterial = mat;
            return t;
        }

        public static ModelSlot Robot(Transform parent)
        {
            var slot = ModelSlot.Create("robot", parent);
            var root = Node(slot.Content, "rig", Vector3.zero, Vector3.zero);
            root.localScale = Vector3.one * RobotScale;
            var bodyMat = Mats.Solid(Palette.RobotBody, 0.65f);
            var visorMat = Mats.Solid(Palette.RobotVisor, 0.85f);
            var eyeMat = Mats.Emissive(Palette.RobotEye, Palette.RobotEye * 1.5f);
            var accent = Mats.Solid(Palette.Blocks[0], 0.6f);
            var joint = Mats.Solid(new Color(0.55f, 0.6f, 0.72f), 0.5f);

            Part(root, "body", Sphere, bodyMat, new Vector3(0f, 0.34f, 0f), new Vector3(0.5f, 0.5f, 0.42f), Vector3.zero);
            var head = Part(root, "head", Sphere, bodyMat, new Vector3(0f, 0.74f, 0f), new Vector3(0.48f, 0.42f, 0.42f), Vector3.zero);
            Part(head, "visor", Sphere, visorMat, new Vector3(0f, -0.02f, -0.3f), new Vector3(0.78f, 0.62f, 0.3f), Vector3.zero);
            Part(head, "eye_l", Sphere, eyeMat, new Vector3(-0.17f, 0.02f, -0.46f), Vector3.one * 0.14f, Vector3.zero);
            Part(head, "eye_r", Sphere, eyeMat, new Vector3(0.17f, 0.02f, -0.46f), Vector3.one * 0.14f, Vector3.zero);
            var antenna = Part(head, "antenna", Cylinder, joint, new Vector3(0f, 0.45f, 0f), new Vector3(0.05f, 0.32f, 0.05f), Vector3.zero);
            Part(antenna, "antenna_ball", Sphere, accent, new Vector3(0f, 1.15f, 0f), new Vector3(3f, 0.5f, 3f), Vector3.zero);

            foreach (var side in new[] { -1, 1 })
            {
                var arm = Node(root, side < 0 ? "arm_l" : "arm_r", new Vector3(0.25f * side, 0.46f, 0f), new Vector3(0f, 0f, 20f * side));
                Part(arm, "upper", Cylinder, joint, Vector3.zero, new Vector3(0.08f, 0.26f, 0.08f), new Vector3(0f, 0f, 180f));
                Part(arm, "hand", Sphere, bodyMat, new Vector3(0f, -0.3f, 0f), Vector3.one * 0.12f, Vector3.zero);
                Part(root, side < 0 ? "foot_l" : "foot_r", Box, joint, new Vector3(0.1f * side, 0.04f, -0.02f), new Vector3(0.14f, 0.08f, 0.18f), Vector3.zero);
            }
            return slot;
        }

        public static ModelSlot Chest(Transform parent)
        {
            var slot = ModelSlot.Create("chest", parent);
            var wood = Mats.Solid(Palette.Chest, 0.35f);
            var trim = Mats.Solid(Palette.ChestTrim, 0.5f);
            var c = slot.Content;
            Part(c, "base", Box, trim, new Vector3(0f, 0.06f, 0f), new Vector3(3.4f, 0.12f, 3.4f), Vector3.zero);
            Part(c, "wall_front", Box, wood, new Vector3(0f, 0.56f, -1.5f), new Vector3(3.2f, 0.9f, 0.2f), Vector3.zero);
            Part(c, "wall_back", Box, wood, new Vector3(0f, 0.56f, 1.5f), new Vector3(3.2f, 0.9f, 0.2f), Vector3.zero);
            Part(c, "wall_left", Box, wood, new Vector3(-1.5f, 0.56f, 0f), new Vector3(0.2f, 0.9f, 2.8f), Vector3.zero);
            Part(c, "wall_right", Box, wood, new Vector3(1.5f, 0.56f, 0f), new Vector3(0.2f, 0.9f, 2.8f), Vector3.zero);
            Part(c, "rim_front", Box, trim, new Vector3(0f, 1.0f, -1.5f), new Vector3(3.3f, 0.1f, 0.28f), Vector3.zero);
            Part(c, "rim_back", Box, trim, new Vector3(0f, 1.0f, 1.5f), new Vector3(3.3f, 0.1f, 0.28f), Vector3.zero);
            Part(c, "rim_left", Box, trim, new Vector3(-1.5f, 1.0f, 0f), new Vector3(0.28f, 0.1f, 2.8f), Vector3.zero);
            Part(c, "rim_right", Box, trim, new Vector3(1.5f, 1.0f, 0f), new Vector3(0.28f, 0.1f, 2.8f), Vector3.zero);
            var lid = Node(c, "lid", new Vector3(0f, 1.05f, 1.6f), new Vector3(110f, 0f, 0f));
            Part(lid, "lid_board", Box, wood, new Vector3(0f, 0.09f, -1.6f), new Vector3(3.3f, 0.18f, 3.3f), Vector3.zero);
            Part(lid, "lid_star", Sphere, trim, new Vector3(0f, 0.2f, -1.6f), new Vector3(0.6f, 0.08f, 0.6f), Vector3.zero);
            return slot;
        }

        public static ModelSlot Lamp(Transform parent)
        {
            var slot = ModelSlot.Create("lamp", parent);
            var swing = Node(slot.Content, "shade", Vector3.zero, Vector3.zero);
            Part(swing, "cord", Cylinder, Mats.Solid(new Color(0.25f, 0.25f, 0.28f), 0.3f), new Vector3(0f, -1.3f, 0f), new Vector3(0.04f, 1.3f, 0.04f), Vector3.zero);
            Part(swing, "shade_mesh", Shade, Mats.Solid(Palette.Lamp, 0.6f), new Vector3(0f, -1.72f, 0f), Vector3.one, Vector3.zero);
            Part(swing, "bulb", Sphere, Mats.Emissive(Palette.LampGlow, Palette.LampGlow * 1.2f), new Vector3(0f, -1.71f, 0f), Vector3.one * 0.28f, Vector3.zero);
            return slot;
        }

        public static ModelSlot Shelf(Transform parent)
        {
            var slot = ModelSlot.Create("shelf", parent);
            var c = slot.Content;
            Part(c, "board", Box, Mats.Solid(Palette.WallTrim, 0.4f), Vector3.zero, new Vector3(2.2f, 0.12f, 0.5f), Vector3.zero);
            Part(c, "toy_cone", Cone, Mats.Solid(Palette.Blocks[3], 0.5f), new Vector3(-0.6f, 0.06f, 0f), new Vector3(0.5f, 0.7f, 0.5f), Vector3.zero);
            Part(c, "toy_cube", Box, Mats.Solid(Palette.Blocks[1], 0.5f), new Vector3(0.5f, 0.26f, 0f), Vector3.one * 0.4f, new Vector3(0f, 20f, 0f));
            return slot;
        }

        public static ModelSlot Bed(Transform parent)
        {
            var slot = ModelSlot.Create("bed", parent);
            var c = slot.Content;
            Part(c, "frame", Box, Mats.Solid(new Color(0.72f, 0.52f, 0.36f), 0.35f), new Vector3(0f, 0.3f, 0f), new Vector3(2.2f, 0.6f, 3.6f), Vector3.zero);
            Part(c, "mattress", Box, Mats.Solid(new Color(0.8f, 0.86f, 0.95f), 0.2f), new Vector3(0f, 0.72f, 0f), new Vector3(2.0f, 0.3f, 3.4f), Vector3.zero);
            Part(c, "pillow", Box, Mats.Solid(Color.white, 0.2f), new Vector3(0f, 0.95f, 1.3f), new Vector3(1.4f, 0.22f, 0.6f), Vector3.zero);
            return slot;
        }

        public static ModelSlot Teddy(Transform parent)
        {
            var slot = ModelSlot.Create("teddy", parent);
            var fur = Mats.Solid(new Color(0.66f, 0.45f, 0.3f), 0.2f);
            var c = slot.Content;
            Part(c, "body", Sphere, fur, new Vector3(0f, 0.35f, 0f), new Vector3(0.6f, 0.7f, 0.55f), Vector3.zero);
            Part(c, "head", Sphere, fur, new Vector3(0f, 0.85f, 0f), Vector3.one * 0.5f, Vector3.zero);
            Part(c, "ear_l", Sphere, fur, new Vector3(-0.2f, 1.05f, 0f), Vector3.one * 0.18f, Vector3.zero);
            Part(c, "ear_r", Sphere, fur, new Vector3(0.2f, 1.05f, 0f), Vector3.one * 0.18f, Vector3.zero);
            return slot;
        }

        public static ModelSlot ToyCar(Transform parent)
        {
            var slot = ModelSlot.Create("toy_car", parent);
            var c = slot.Content;
            var wheel = Mats.Solid(new Color(0.2f, 0.2f, 0.24f), 0.4f);
            Part(c, "chassis", Box, Mats.Solid(Palette.Blocks[1], 0.7f), new Vector3(0f, 0.22f, 0f), new Vector3(0.9f, 0.26f, 0.5f), Vector3.zero);
            Part(c, "cabin", Box, Mats.Solid(Palette.Blocks[2], 0.7f), new Vector3(-0.08f, 0.44f, 0f), new Vector3(0.45f, 0.22f, 0.44f), Vector3.zero);
            foreach (var x in new[] { -0.3f, 0.3f })
                foreach (var z in new[] { -0.27f, 0.27f })
                    Part(c, "wheel", Cylinder, wheel, new Vector3(x, 0.12f, z), new Vector3(0.24f, 0.08f, 0.24f), new Vector3(90f, 0f, 0f));
            return slot;
        }

        public static ModelSlot BlockStack(Transform parent)
        {
            var slot = ModelSlot.Create("block_stack", parent);
            var c = slot.Content;
            for (int i = 0; i < 3; i++)
                Part(c, "cube", Box, Mats.Solid(Palette.Blocks[(i * 2) % 5], 0.6f), new Vector3(i * 0.08f, 0.2f + i * 0.4f, 0f), Vector3.one * 0.4f, new Vector3(0f, i * 17f, 0f));
            return slot;
        }

        public static ModelSlot Window(Transform parent)
        {
            var slot = ModelSlot.Create("window", parent);
            var c = slot.Content;
            var frame = Mats.Solid(Color.white, 0.4f);
            Part(c, "pane", Box, Mats.Emissive(new Color(0.85f, 0.93f, 1f), new Color(0.55f, 0.62f, 0.7f)), Vector3.zero, new Vector3(2.2f, 2.6f, 0.05f), Vector3.zero);
            Part(c, "frame_top", Box, frame, new Vector3(0f, 1.35f, -0.05f), new Vector3(2.4f, 0.12f, 0.12f), Vector3.zero);
            Part(c, "frame_bottom", Box, frame, new Vector3(0f, -1.35f, -0.05f), new Vector3(2.4f, 0.12f, 0.12f), Vector3.zero);
            Part(c, "frame_mid", Box, frame, new Vector3(0f, 0f, -0.05f), new Vector3(0.1f, 2.6f, 0.1f), Vector3.zero);
            return slot;
        }
    }
}
