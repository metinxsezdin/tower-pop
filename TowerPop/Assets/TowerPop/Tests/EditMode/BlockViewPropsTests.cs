using System.Reflection;
using NUnit.Framework;
using TowerPop.Logic;
using UnityEngine;

namespace TowerPop.Tests
{
    public class BlockViewPropsTests
    {
        // Playworks Renderer.SetPropertyBlock değerleri kopyalamıyor, MaterialPropertyBlock'un
        // referansını saklıyor. Bloklar tek bir blok paylaşırsa export'ta hepsi son ayarlanan
        // rengi gösterir. Unity kopyaladığı için bu yalnızca paylaşımın kendisiyle yakalanır.
        [Test]
        public void EachBlockHasOwnPropertyBlock()
        {
            var mat = new Material(Shader.Find("Standard"));
            var root = new GameObject("root").transform;
            try
            {
                var a = BlockView.Create(root, mat);
                var b = BlockView.Create(root, mat);
                a.SetCell(0, Special.None);
                b.SetCell(1, Special.None);

                var field = typeof(BlockView).GetField("props",
                    BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static);
                Assert.IsNotNull(field);
                Assert.IsNotNull(field.GetValue(a));
                Assert.AreNotSame(field.GetValue(a), field.GetValue(b));
            }
            finally
            {
                Object.DestroyImmediate(root.gameObject);
                Object.DestroyImmediate(mat);
            }
        }

        // URP/Lit rengi _BaseColor'dan okur; _Color yazmak bloğu beyaz bırakır.
        [Test]
        public void BlockColorGoesToUrpBaseColor()
        {
            var mat = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            var root = new GameObject("root").transform;
            try
            {
                var view = BlockView.Create(root, mat);
                view.SetCell(0, Special.None);
                var renderer = view.transform.Find("pivot/mesh").GetComponent<MeshRenderer>();
                var block = new MaterialPropertyBlock();
                renderer.GetPropertyBlock(block);
                var c = block.GetColor("_BaseColor");
                var expected = Palette.Block(0);
                Assert.AreEqual(expected.r, c.r, 1e-3f);
                Assert.AreEqual(expected.g, c.g, 1e-3f);
                Assert.AreEqual(expected.b, c.b, 1e-3f);
            }
            finally
            {
                Object.DestroyImmediate(root.gameObject);
                Object.DestroyImmediate(mat);
            }
        }
    }
}
