using NUnit.Framework;
using TowerPop.Logic;

namespace TowerPop.Tests
{
    public class FeederTests
    {
        sealed class CheckingSource : IColorSource
        {
            readonly Feeder inner;
            public int Violations;
            public CheckingSource(uint seed) { inner = new Feeder(seed); }

            public int NextColor(Board board, int col, int row)
            {
                int color = inner.NextColor(board, col, row);
                if (Feeder.MakesLine(board, col, row, color)) Violations++;
                if (color < 0 || color >= Board.ColorCount) Violations++;
                return color;
            }
        }

        [Test]
        public void FreshBoardHasNoLines()
        {
            var b = new Board(new Feeder(7u), Board.Rows - 1, 7u);
            b.FillEmpty();
            Assert.AreEqual(0, b.FindRuns().Count);
        }

        [Test]
        public void LongPlayNeverPlacesLinesAndAlwaysHasAMove()
        {
            var source = new CheckingSource(11u);
            var b = new Board(source, 8, 11u);
            b.FillEmpty();
            b.Stabilize();

            for (int i = 0; i < 1500; i++)
            {
                if (i % 7 == 6)
                {
                    b.SetPlayableRows(5 + i % 5);
                }
                else
                {
                    int c1, r1, c2, r2;
                    Assert.IsTrue(b.FindMove(out c1, out r1, out c2, out r2), "hamle yok, adım " + i);
                    Assert.IsTrue(b.TrySwap(c1, r1, c2, r2).Accepted, "hamle reddedildi, adım " + i);
                }
                Assert.AreEqual(0, b.FindRuns().Count, "çözülmemiş eşleşme, adım " + i);
                Assert.IsTrue(b.HasMove(), "karıştırma hamle bırakmadı, adım " + i);
            }
            Assert.AreEqual(0, source.Violations);
        }

        [Test]
        public void BoardWithoutMovesShufflesOnStabilize()
        {
            // Her renk bir satırda en fazla iki kez ve aralıklı: hiçbir swap üçlü kurmaz.
            var b = TestBoards.Make(2, new ScriptedSource(), "RBYGPRBY", "YGPRBYGP");
            b.AutoShuffle = true;
            Assert.IsFalse(b.HasMove());

            b.Stabilize();

            Assert.AreEqual(2 * Board.Cols, TestBoards.Count(b, EventKind.Shuffled));
            Assert.IsTrue(b.HasMove());
            Assert.AreEqual(0, b.FindRuns().Count);
        }

        [Test]
        public void StabilizeResolvesAuthoredMatches()
        {
            var b = TestBoards.Make(6, "RRR.....");
            var res = b.Stabilize();
            Assert.AreEqual(3, res.Cleared);
        }

        [Test]
        public void BombCountsAsAMove()
        {
            var b = TestBoards.Make(2, new ScriptedSource(), "#BYGPRBY", "YGPRBYGP");
            Assert.IsTrue(b.HasMove());
        }
    }
}
