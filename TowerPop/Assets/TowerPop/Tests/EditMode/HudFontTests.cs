using NUnit.Framework;
using UnityEngine;

namespace TowerPop.Tests
{
    public class HudFontTests
    {
        // Playworks'te Resources.GetBuiltinResource uygulanmamış: HUD fontu projedeki
        // Resources/Fonts/Fredoka-Bold.ttf'ten gelir (luna.json unity.assets.includes).
        [Test]
        public void HudFontLoadsFromResources()
        {
            var font = Resources.Load<Font>("Fonts/Fredoka-Bold");
            Assert.IsNotNull(font);
        }

        [Test]
        public void HudLabelsUseProjectFont()
        {
            var cam = new GameObject("cam").AddComponent<Camera>();
            var hud = new Hud(cam);
            try
            {
                foreach (var text in hud.Root.GetComponentsInChildren<UnityEngine.UI.Text>(true))
                    Assert.AreEqual("Fredoka-Bold", text.font != null ? text.font.name : null, text.name);
            }
            finally
            {
                Object.DestroyImmediate(hud.Root);
                Object.DestroyImmediate(cam.gameObject);
            }
        }
    }
}
