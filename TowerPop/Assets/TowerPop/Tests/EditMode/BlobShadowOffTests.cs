using NUnit.Framework;
using TowerPop.Logic;
using UnityEngine;

namespace TowerPop.Tests
{
    // Gerçek zamanlı URP gölgesi Playworks'te çalışıyor; sahte blob gölgeler üst üste ikinci gölge verir.
    public class BlobShadowOffTests
    {
        [Test]
        public void WorldHasNoBlobShadows()
        {
            var world = WorldBuilder.Build(null);
            try
            {
                foreach (var t in world.Root.GetComponentsInChildren<Transform>(true))
                    Assert.AreNotEqual("blob_shadow", t.name, t.parent != null ? t.parent.name : "");
            }
            finally
            {
                Object.DestroyImmediate(world.Root.gameObject);
            }
        }

        [Test]
        public void BlockHasNoBlobShadow()
        {
            var mat = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            var root = new GameObject("root").transform;
            try
            {
                var view = BlockView.Create(root, mat);
                view.SetCell(0, Special.None);
                Assert.IsNull(view.transform.Find("pivot/shadow"));
            }
            finally
            {
                Object.DestroyImmediate(root.gameObject);
                Object.DestroyImmediate(mat);
            }
        }
    }
}
