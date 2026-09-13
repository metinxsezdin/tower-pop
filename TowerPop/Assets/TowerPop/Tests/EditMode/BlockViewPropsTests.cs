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
    }
}
