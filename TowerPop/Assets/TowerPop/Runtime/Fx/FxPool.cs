using System.Collections.Generic;
using UnityEngine;

namespace TowerPop
{
    /// ParticleSystem yerine: sabit kapasiteli mesh parçaları, elle entegre edilir.
    public sealed class FxPool
    {
        sealed class Piece
        {
            public Transform T;
            public MeshRenderer R;
            public Vector3 Vel;
            public Vector3 Spin;
            public Vector3 Scale;
            public float Life;
            public float Age;
            public bool Alive;
        }

        readonly List<Piece> pieces;
        readonly MaterialPropertyBlock props = new MaterialPropertyBlock();
        int cursor;

        public int AliveCount { get; private set; }

        public FxPool(Transform parent, Mesh mesh, Material mat, int capacity)
        {
            pieces = new List<Piece>(capacity);
            var root = Objects.Create("fx").transform;
            root.SetParent(parent, false);
            for (int i = 0; i < capacity; i++)
            {
                var go = Objects.Create("p");
                go.transform.SetParent(root, false);
                go.AddComponent<MeshFilter>().sharedMesh = mesh;
                var r = go.AddComponent<MeshRenderer>();
                r.sharedMaterial = mat;
                r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                go.SetActive(false);
                pieces.Add(new Piece { T = go.transform, R = r });
            }
        }

        public void Spawn(Vector3 pos, Vector3 vel, Vector3 spin, Color color, float life, Vector3 scale)
        {
            Piece p = null;
            for (int i = 0; i < pieces.Count && p == null; i++)
            {
                var candidate = pieces[(cursor + i) % pieces.Count];
                if (!candidate.Alive) { p = candidate; cursor = (cursor + i + 1) % pieces.Count; }
            }
            if (p == null) return;
            p.Alive = true;
            p.Age = 0f;
            p.Life = life;
            p.Vel = vel;
            p.Spin = spin;
            p.Scale = scale;
            p.T.position = pos;
            p.T.rotation = Random.rotation;
            p.T.localScale = scale;
            props.SetColor("_BaseColor", color); // Mats malzemeleri URP/Lit.
            p.R.SetPropertyBlock(props);
            p.T.gameObject.SetActive(true);
            AliveCount++;
        }

        public void Tick(float dt, float gravity, float drag)
        {
            for (int i = 0; i < pieces.Count; i++)
            {
                var p = pieces[i];
                if (!p.Alive) continue;
                p.Age += dt;
                if (p.Age >= p.Life)
                {
                    p.Alive = false;
                    p.T.gameObject.SetActive(false);
                    AliveCount--;
                    continue;
                }
                p.Vel.y -= gravity * dt;
                p.Vel *= Mathf.Max(0f, 1f - drag * dt);
                p.T.position += p.Vel * dt;
                p.T.rotation = p.T.rotation * Quaternion.Euler(p.Spin * dt);
                float k = p.Age / p.Life;
                p.T.localScale = p.Scale * (1f - k * k * k);
            }
        }
    }
}
