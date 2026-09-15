// Tripo GLB'leri için küçük okuyucu: tek mesh / tek primitive, gömülü JPEG doku.
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEngine;

namespace TowerPop.EditorTools
{
    public sealed class GlbMesh
    {
        public Vector3[] Positions;
        public Vector3[] Normals;
        public Vector2[] Uvs;
        public int[] Indices;
        public byte[] Image;

        [Serializable] class Gltf { public Accessor[] accessors; public BufferView[] bufferViews; public GMesh[] meshes; public GImage[] images; }
        [Serializable] class Accessor { public int bufferView; public int byteOffset; public int componentType; public int count; }
        [Serializable] class BufferView { public int byteOffset; public int byteLength; }
        [Serializable] class GMesh { public Prim[] primitives; }
        [Serializable] class Prim { public Attr attributes; public int indices; }
        [Serializable] class Attr { public int POSITION = -1; public int NORMAL = -1; public int TEXCOORD_0 = -1; }
        [Serializable] class GImage { public int bufferView; }

        public static GlbMesh Load(string path)
        {
            byte[] data = File.ReadAllBytes(path);
            int off = 12, bin = -1;
            Gltf gltf = null;
            while (off < data.Length)
            {
                int len = BitConverter.ToInt32(data, off), kind = BitConverter.ToInt32(data, off + 4);
                off += 8;
                if (kind == 0x4E4F534A) gltf = JsonUtility.FromJson<Gltf>(Encoding.UTF8.GetString(data, off, len));
                else if (kind == 0x004E4942) bin = off;
                off += len;
            }
            var prim = gltf.meshes[0].primitives[0];
            var mesh = new GlbMesh();
            mesh.Positions = Vec3(gltf, data, bin, prim.attributes.POSITION);
            mesh.Normals = Vec3(gltf, data, bin, prim.attributes.NORMAL);
            mesh.Uvs = Vec2(gltf, data, bin, prim.attributes.TEXCOORD_0);
            mesh.Indices = Ints(gltf, data, bin, prim.indices);
            if (gltf.images != null && gltf.images.Length > 0)
            {
                var view = gltf.bufferViews[gltf.images[0].bufferView];
                mesh.Image = new byte[view.byteLength];
                Buffer.BlockCopy(data, bin + view.byteOffset, mesh.Image, 0, view.byteLength);
            }
            return mesh;
        }

        /// Aynı konumdaki köşeler ve üçgenlerle bağlı parçalar; köşe sayısına göre büyükten küçüğe.
        public List<List<int>> Components()
        {
            var parent = new int[Positions.Length];
            for (int i = 0; i < parent.Length; i++) parent[i] = i;
            var firstAt = new Dictionary<Vector3Int, int>();
            for (int i = 0; i < Positions.Length; i++)
            {
                var p = Positions[i];
                var k = new Vector3Int(Mathf.RoundToInt(p.x * 10000f), Mathf.RoundToInt(p.y * 10000f), Mathf.RoundToInt(p.z * 10000f));
                int j;
                if (firstAt.TryGetValue(k, out j)) Union(parent, i, j); else firstAt[k] = i;
            }
            for (int t = 0; t < Indices.Length; t += 3) { Union(parent, Indices[t], Indices[t + 1]); Union(parent, Indices[t], Indices[t + 2]); }
            var groups = new Dictionary<int, List<int>>();
            for (int i = 0; i < Positions.Length; i++)
            {
                int r = Find(parent, i);
                List<int> g;
                if (!groups.TryGetValue(r, out g)) groups[r] = g = new List<int>();
                g.Add(i);
            }
            var list = new List<List<int>>(groups.Values);
            list.Sort((a, b) => b.Count.CompareTo(a.Count));
            return list;
        }

        /// Seçilen üçgenlerden mesh. transform köşeyi, normalTransform normali dönüştürür;
        /// mirror true ise sarım ters çevrilir (z aynası). UV'nin v'si Unity için çevrilir.
        public Mesh Build(string name, Func<int, bool> takeTriangle, Func<Vector3, Vector3> transform, Func<Vector3, Vector3> normalTransform, bool mirror)
        {
            var map = new Dictionary<int, int>();
            var verts = new List<Vector3>(); var norms = new List<Vector3>(); var uvs = new List<Vector2>(); var tris = new List<int>();
            Func<int, int> get = i =>
            {
                int m;
                if (map.TryGetValue(i, out m)) return m;
                m = verts.Count; map[i] = m;
                verts.Add(transform(Positions[i]));
                norms.Add(normalTransform(Normals[i]).normalized);
                uvs.Add(new Vector2(Uvs[i].x, 1f - Uvs[i].y));
                return m;
            };
            for (int t = 0; t < Indices.Length; t += 3)
            {
                if (!takeTriangle(t)) continue;
                int a = get(Indices[t]), b = get(Indices[t + 1]), c = get(Indices[t + 2]);
                if (mirror) { tris.Add(a); tris.Add(c); tris.Add(b); }
                else { tris.Add(a); tris.Add(b); tris.Add(c); }
            }
            var mesh = new Mesh { name = name };
            mesh.SetVertices(verts);
            mesh.SetNormals(norms);
            mesh.SetUVs(0, uvs);
            mesh.SetTriangles(tris, 0);
            mesh.RecalculateBounds();
            mesh.RecalculateTangents();
            return mesh;
        }

        static int Find(int[] p, int x) { while (p[x] != x) { p[x] = p[p[x]]; x = p[x]; } return x; }
        static void Union(int[] p, int a, int b) { a = Find(p, a); b = Find(p, b); if (a != b) p[b] = a; }
        static int Start(Gltf g, int bin, Accessor a) { return bin + g.bufferViews[a.bufferView].byteOffset + a.byteOffset; }

        static Vector3[] Vec3(Gltf g, byte[] d, int bin, int index)
        {
            var a = g.accessors[index]; int o = Start(g, bin, a); var r = new Vector3[a.count];
            for (int i = 0; i < a.count; i++, o += 12) r[i] = new Vector3(BitConverter.ToSingle(d, o), BitConverter.ToSingle(d, o + 4), BitConverter.ToSingle(d, o + 8));
            return r;
        }

        static Vector2[] Vec2(Gltf g, byte[] d, int bin, int index)
        {
            var a = g.accessors[index]; int o = Start(g, bin, a); var r = new Vector2[a.count];
            for (int i = 0; i < a.count; i++, o += 8) r[i] = new Vector2(BitConverter.ToSingle(d, o), BitConverter.ToSingle(d, o + 4));
            return r;
        }

        static int[] Ints(Gltf g, byte[] d, int bin, int index)
        {
            var a = g.accessors[index]; int o = Start(g, bin, a); var r = new int[a.count];
            for (int i = 0; i < a.count; i++)
            {
                if (a.componentType == 5125) { r[i] = (int)BitConverter.ToUInt32(d, o); o += 4; }
                else if (a.componentType == 5123) { r[i] = BitConverter.ToUInt16(d, o); o += 2; }
                else { r[i] = d[o]; o += 1; }
            }
            return r;
        }
    }
}
