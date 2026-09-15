using NUnit.Framework;
using UnityEngine;

namespace TowerPop.Tests
{
    public class PaletteSaturationTests
    {
        // Kule blokları (Palette.Block) temel paletten daha doygun; UI ve oyuncaklar Palette.Blocks'u kullanır.
        [Test]
        public void BlockColorsAreMoreSaturatedThanBasePalette()
        {
            for (int i = 0; i < Palette.Blocks.Length; i++)
            {
                float h0, s0, v0, h1, s1, v1;
                Color.RGBToHSV(Palette.Blocks[i], out h0, out s0, out v0);
                Color.RGBToHSV(Palette.Block(i), out h1, out s1, out v1);
                Assert.Greater(s1, s0 + 0.03f, "renk " + i);
                float dh = Mathf.Abs(h1 - h0);
                Assert.Less(Mathf.Min(dh, 1f - dh), 0.03f, "ton kaymamalı: renk " + i);
            }
        }

        [Test]
        public void InvalidColorStaysBombWhite()
        {
            Assert.AreEqual(Palette.BombWhite, Palette.Block(-1));
        }
    }
}
