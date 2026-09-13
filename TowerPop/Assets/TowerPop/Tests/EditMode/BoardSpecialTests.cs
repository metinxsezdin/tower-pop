using NUnit.Framework;
using TowerPop.Logic;

namespace TowerPop.Tests
{
    public class BoardSpecialTests
    {
        [Test]
        public void FourInLineCreatesBladeAtSwapCell()
        {
            var b = TestBoards.Make(6, "RRBR....", "..R.....");
            var res = b.TrySwap(2, 0, 2, 1);
            Assert.IsTrue(res.Accepted);
            Assert.AreEqual(3, res.Cleared);
            Assert.AreEqual(Special.Blade, b.Get(2, 0).Special);
            Assert.AreEqual(0, b.Get(2, 0).Color);
            Assert.AreEqual(1, TestBoards.Count(b, EventKind.SpecialCreated));
        }

        [Test]
        public void FiveInLineCreatesColorlessBomb()
        {
            var b = TestBoards.Make(6, "RRBRR...", "..R.....");
            var res = b.TrySwap(2, 0, 2, 1);
            Assert.AreEqual(4, res.Cleared);
            Assert.AreEqual(Special.Bomb, b.Get(2, 0).Special);
            Assert.AreEqual(Cell.Colorless, b.Get(2, 0).Color);
        }

        [Test]
        public void FullRingCreatesBomb()
        {
            var b = TestBoards.Make(6, "RRRBRRRR", "...R....");
            var res = b.TrySwap(3, 0, 3, 1);
            Assert.AreEqual(7, res.Cleared);
            Assert.AreEqual(Special.Bomb, b.Get(3, 0).Special);
        }

        [Test]
        public void BladeInMatchClearsItsWholeRow()
        {
            var b = TestBoards.Make(6, "r.......", "R.......", "B.......", "R.......");
            var res = b.TrySwap(0, 2, 0, 3);
            Assert.IsTrue(res.Accepted);
            Assert.AreEqual(1, TestBoards.Count(b, EventKind.SpecialFired));
            // Satır 0'ın 8 hücresi + sütundaki iki kırmızı.
            Assert.AreEqual(10, res.Cleared);
        }

        [Test]
        public void BombSwapClearsEveryPlayableCellOfNeighborColor()
        {
            var b = TestBoards.Make(6, "#R......", "..R.....", "....R...");
            var res = b.TrySwap(0, 0, 1, 0);
            Assert.IsTrue(res.Accepted);
            Assert.AreEqual(4, res.Cleared);

            BoardEvent fired = default(BoardEvent);
            foreach (var e in b.Events) if (e.Kind == EventKind.SpecialFired) fired = e;
            Assert.AreEqual(Special.Bomb, fired.Special);
            Assert.AreEqual(0, fired.Color);

            for (int r = 0; r < b.PlayableRows; r++)
                for (int c = 0; c < Board.Cols; c++)
                    Assert.AreNotEqual(0, b.Get(c, r).Color);
        }

        [Test]
        public void TwoBombsClearWholePlayableArea()
        {
            var b = TestBoards.Make(2, "##......");
            var res = b.TrySwap(0, 0, 1, 0);
            Assert.AreEqual(Board.Cols * 2, res.Cleared);
        }
    }
}
