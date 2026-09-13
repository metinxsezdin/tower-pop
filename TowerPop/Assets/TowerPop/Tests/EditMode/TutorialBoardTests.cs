using NUnit.Framework;
using TowerPop.Logic;

namespace TowerPop.Tests
{
    public class TutorialBoardTests
    {
        [Test]
        public void StartsStableWithMoves()
        {
            var b = TutorialBoard.Create(new Feeder(20260913u), 20260913u);
            Assert.AreEqual(6, b.PlayableRows);
            Assert.AreEqual(0, b.FindRuns().Count);
            Assert.IsTrue(b.HasMove());
        }

        [Test]
        public void TutorialMoveChains()
        {
            var b = TutorialBoard.Create(new Feeder(20260913u), 20260913u);
            var res = b.TrySwap(TutorialBoard.MoveCol, TutorialBoard.FromRow, TutorialBoard.MoveCol, TutorialBoard.ToRow);
            Assert.IsTrue(res.Accepted);
            Assert.GreaterOrEqual(res.MaxChain, 2);
            Assert.GreaterOrEqual(res.Cleared, 6);
        }
    }
}
