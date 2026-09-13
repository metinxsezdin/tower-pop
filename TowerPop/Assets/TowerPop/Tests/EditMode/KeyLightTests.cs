using NUnit.Framework;
using UnityEngine;

namespace TowerPop.Tests
{
    public class KeyLightTests
    {
        [Test]
        public void BuildUsesSceneKeyLightWhenPresent()
        {
            var sceneKey = new GameObject(WorldBuilder.KeyLightName).AddComponent<Light>();
            sceneKey.type = LightType.Directional;
            var world = WorldBuilder.Build(null);
            try
            {
                Assert.AreSame(sceneKey, world.Key);
                Assert.IsNull(world.Key.transform.parent, "sahne ışığı dünya köküne taşınmamalı");
                Assert.AreEqual(1.05f, world.Key.intensity, 1e-4f);
                // Soft; Playworks export'unda yumuşak toplayıcı varyantının stripping'e takılmaması gerekir (WorldBuilder.ConfigureKey).
                Assert.AreEqual(LightShadows.Soft, world.Key.shadows);
            }
            finally
            {
                Object.DestroyImmediate(world.Root.gameObject);
                Object.DestroyImmediate(sceneKey.gameObject);
            }
        }

        [Test]
        public void BuildCreatesDirectionalKeyWithoutScene()
        {
            var world = WorldBuilder.Build(null);
            try
            {
                Assert.IsNotNull(world.Key);
                Assert.AreEqual(LightType.Directional, world.Key.type);
                Assert.IsTrue(world.Key.transform.IsChildOf(world.Root));
            }
            finally
            {
                Object.DestroyImmediate(world.Root.gameObject);
            }
        }
    }
}
