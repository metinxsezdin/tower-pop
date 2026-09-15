using TowerPop.Logic;
using UnityEngine;
using UnityEngine.Rendering;

namespace TowerPop
{
    public sealed class BlockView : MonoBehaviour
    {
        // Blok başına ayrı: Playworks SetPropertyBlock değerleri kopyalamıyor, referansı saklıyor.
        MaterialPropertyBlock props;

        public int ColorId { get; private set; }
        public Special Special { get; private set; }
        public int TargetCol;
        public int TargetRow;
        public Tw Anim;
        public int Generation;

        Transform pivot;
        MeshFilter filter;
        MeshRenderer meshRenderer;
        float dim = 1f;
        float flash;
        float pop = 1f;
        Vector3 squash = Vector3.one;

        public Transform Pivot { get { return pivot; } }
        public bool Visible { get { return meshRenderer.enabled; } }

        public static BlockView Create(Transform parent, Material mat)
        {
            var go = Objects.Create("block");
            go.transform.SetParent(parent, false);
            var view = go.AddComponent<BlockView>();

            view.pivot = Objects.Create("pivot").transform;
            view.pivot.SetParent(go.transform, false);
            view.pivot.localPosition = new Vector3(0f, 0f, TowerGeometry.MidRadius);

            var meshGo = Objects.Create("mesh");
            meshGo.transform.SetParent(view.pivot, false);
            meshGo.transform.localPosition = new Vector3(0f, 0f, -TowerGeometry.MidRadius);
            view.filter = meshGo.AddComponent<MeshFilter>();
            view.meshRenderer = meshGo.AddComponent<MeshRenderer>();
            view.meshRenderer.sharedMaterial = mat;
            view.meshRenderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.On; 
            view.meshRenderer.receiveShadows = true;
            return view;
        }

        public static float RowY(int row)
        {
            return -(row + 0.5f) * TowerGeometry.RingHeight;
        }

        public void SetCell(int color, Special special)
        {
            ColorId = color;
            Special = special;
            filter.sharedMesh = WedgeMesh.Get(WedgeMesh.SymbolCell(color, special));
            ApplyColor();
        }

        public void SetDim(float value)
        {
            if (Mathf.Abs(value - dim) < 1e-4f) return;
            dim = value;
            ApplyColor();
        }

        public void SetFlash(float value)
        {
            flash = value;
            ApplyColor();
        }

        public void SetVisible(bool visible)
        {
            if (meshRenderer.enabled != visible) meshRenderer.enabled = visible;
        }

        public void SetPop(float value)
        {
            pop = value;
            pivot.localScale = squash * pop;
        }

        public void SetSquash(Vector3 value)
        {
            squash = value;
            pivot.localScale = squash * pop;
        }

        public void Place(int col, int row)
        {
            TargetCol = col;
            TargetRow = row;
            SetPose(col * TowerGeometry.ColumnDegrees, RowY(row));
        }

        public void SetPose(float yawDeg, float y)
        {
            transform.localRotation = Quaternion.Euler(0f, yawDeg, 0f);
            transform.localPosition = new Vector3(0f, y, 0f);
        }

        public void KillAnim()
        {
            if (Anim != null) Anim.Kill();
            Anim = null;
        }

        void ApplyColor()
        {
            if (props == null) props = new MaterialPropertyBlock();
            Color c = Palette.Block(ColorId) * dim;
            c = Color.Lerp(c, Color.white, flash);
            c.a = 1f;
            props.SetColor("_BaseColor", c); // URP/Lit rengi _BaseColor'dan okur.
            meshRenderer.SetPropertyBlock(props);
        }
    }
}
