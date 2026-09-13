using TowerPop.Logic;
using UnityEngine;
using UnityEngine.UI;

namespace TowerPop
{
    public class SpikeProbe : MonoBehaviour
    {
        Transform cube;

        void Start()
        {
            var baseMat = Resources.Load<Material>("Materials/Base");
            var go = new GameObject("proc-cube");
            var mf = go.AddComponent<MeshFilter>();
            var mr = go.AddComponent<MeshRenderer>();
            mf.sharedMesh = BuildCube();
            var mat = new Material(baseMat);
            mat.color = new Color(0.95f, 0.75f, 0.1f);
            mr.sharedMaterial = mat;
            cube = go.transform;

            var canvasGo = new GameObject("canvas");
            var canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvasGo.AddComponent<CanvasScaler>();

            var imgGo = new GameObject("pill");
            imgGo.transform.SetParent(canvasGo.transform, false);
            var img = imgGo.AddComponent<Image>();
            img.sprite = Sprite.Create(RoundTex(64), new Rect(0, 0, 64, 64), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect, new Vector4(24, 24, 24, 24));
            img.type = Image.Type.Sliced;
            var rt = img.rectTransform;
            rt.anchoredPosition = new Vector2(0, 200);
            rt.sizeDelta = new Vector2(420, 110);

            var txtGo = new GameObject("label");
            txtGo.transform.SetParent(imgGo.transform, false);
            var txt = txtGo.AddComponent<Text>();
            txt.font = (Font)Resources.GetBuiltinResource(typeof(Font), "LegacyRuntime.ttf");
            txt.fontSize = 48;
            txt.alignment = TextAnchor.MiddleCenter;
            txt.color = new Color(0.3f, 0.15f, 0.15f);
            txt.text = TowerPopInfo.Name;
            var trt = txt.rectTransform;
            trt.anchorMin = Vector2.zero; trt.anchorMax = Vector2.one;
            trt.offsetMin = Vector2.zero; trt.offsetMax = Vector2.zero;
        }

        void Update()
        {
            if (cube != null) cube.Rotate(0f, 60f * Time.deltaTime, 0f);
        }

        static Mesh BuildCube()
        {
            var m = new Mesh();
            var v = new Vector3[24]; var n = new Vector3[24]; var t = new int[36];
            Vector3[] dirs = { Vector3.right, Vector3.left, Vector3.up, Vector3.down, Vector3.forward, Vector3.back };
            for (int f = 0; f < 6; f++)
            {
                Vector3 d = dirs[f];
                Vector3 a = Mathf.Abs(d.y) > 0.5f ? Vector3.right : Vector3.up;
                Vector3 b = Vector3.Cross(d, a);
                for (int i = 0; i < 4; i++)
                {
                    float sa = (i == 0 || i == 3) ? -0.5f : 0.5f;
                    float sb = (i < 2) ? -0.5f : 0.5f;
                    v[f * 4 + i] = d * 0.5f + a * sa + b * sb;
                    n[f * 4 + i] = d;
                }
                int o = f * 4;
                t[f * 6] = o; t[f * 6 + 1] = o + 1; t[f * 6 + 2] = o + 2;
                t[f * 6 + 3] = o; t[f * 6 + 4] = o + 2; t[f * 6 + 5] = o + 3;
            }
            m.vertices = v; m.normals = n; m.triangles = t;
            m.RecalculateBounds();
            return m;
        }

        static Texture2D RoundTex(int size)
        {
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            float r = size * 0.5f;
            for (int y = 0; y < size; y++)
                for (int x = 0; x < size; x++)
                {
                    float dx = Mathf.Max(Mathf.Abs(x + 0.5f - r) - (r - 24f), 0f);
                    float dy = Mathf.Max(Mathf.Abs(y + 0.5f - r) - (r - 24f), 0f);
                    float a = Mathf.Clamp01(24f - Mathf.Sqrt(dx * dx + dy * dy));
                    tex.SetPixel(x, y, new Color(1f, 0.96f, 0.9f, a));
                }
            tex.Apply();
            return tex;
        }
    }
}
