using NUnit.Framework;
using TowerPop.Logic;

namespace TowerPop.Tests
{
    public class BoardMatchTests
    {
        [Test]
        public void HorizontalRunIsFound()
        {
            var b = TestBoards.Make(6, "RRR.....");
            var runs = b.FindRuns();
            Assert.AreEqual(1, runs.Count);
            Assert.IsTrue(runs[0].Horizontal);
            Assert.AreEqual(0, runs[0].Start);
            Assert.AreEqual(3, runs[0].Length);
        }

        [Test]
        public void HorizontalRunWrapsAroundTheRing()
        {
            var b = TestBoards.Make(6, "RR.....R");
            var runs = b.FindRuns();
            Assert.AreEqual(1, runs.Count);
            Assert.AreEqual(7, runs[0].Start);
            Assert.AreEqual(3, runs[0].Length);
            int col, row;
            Board.RunCell(runs[0], 2, out col, out row);
            Assert.AreEqual(1, col);
            Assert.AreEqual(0, row);
        }

        [Test]
        public void FullRingIsOneRunOfEight()
        {
            var b = TestBoards.Make(6, "RRRRRRRR");
            var runs = b.FindRuns();
            Assert.AreEqual(1, runs.Count);
            Assert.AreEqual(8, runs[0].Length);
        }

        [Test]
        public void VerticalRunIsFound()
        {
            var b = TestBoards.Make(6, "R.......", "R.......", "R.......");
            var runs = b.FindRuns();
            Assert.AreEqual(1, runs.Count);
            Assert.IsFalse(runs[0].Horizontal);
            Assert.AreEqual(0, runs[0].Line);
            Assert.AreEqual(3, runs[0].Length);
        }

        [Test]
        public void RunsBelowPlayableRowsAreIgnored()
        {
            var b = TestBoards.Make(2, "R.......", "R.......", "R.......");
            Assert.AreEqual(0, b.FindRuns().Count);
        }

        [Test]
        public void AdjacencyWrapsHorizontallyButNotVertically()
        {
            Assert.IsTrue(Board.Adjacent(7, 3, 0, 3));
            Assert.IsTrue(Board.Adjacent(2, 3, 2, 4));
            Assert.IsFalse(Board.Adjacent(2, 3, 3, 4));
            Assert.IsFalse(Board.Adjacent(2, 3, 4, 3));
        }
    }
}
