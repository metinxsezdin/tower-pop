using NUnit.Framework;
using TowerPop.Logic;

namespace TowerPop.Tests
{
    public class BoardResolveTests
    {
        [Test]
        public void NonAdjacentSwapIsIgnoredWithoutEvents()
        {
            var b = TestBoards.Make(6, "RB.R....");
            var res = b.TrySwap(0, 0, 3, 0);
            Assert.IsFalse(res.Accepted);
            Assert.AreEqual(0, b.Events.Count);
        }

        [Test]
        public void SwapBelowPlayableRowsIsIgnored()
        {
            var b = TestBoards.Make(2, "RRBR....", "........", "..R.....");
            var res = b.TrySwap(2, 1, 2, 2);
            Assert.IsFalse(res.Accepted);
            Assert.AreEqual(0, b.Events.Count);
        }

        [Test]
        public void SwapWithoutMatchIsRejectedAndBoardUnchanged()
        {
            var b = TestBoards.Make(6, "RB......");
            var res = b.TrySwap(0, 0, 1, 0);
            Assert.IsFalse(res.Accepted);
            Assert.AreEqual(1, TestBoards.Count(b, EventKind.Rejected));
            Assert.AreEqual(0, b.Get(0, 0).Color);
            Assert.AreEqual(1, b.Get(1, 0).Color);
        }

        [Test]
        public void AcceptedSwapClearsRunAndReportsPush()
        {
            var b = TestBoards.Make(6, new ScriptedSource(500, 501, 502), "RRBR....");
            var res = b.TrySwap(2, 0, 3, 0);
            Assert.IsTrue(res.Accepted);
            Assert.AreEqual(3, res.Cleared);
            Assert.AreEqual(3, res.PushUnits);
            Assert.AreEqual(1, res.MaxChain);
            Assert.AreEqual(1, TestBoards.Count(b, EventKind.Swapped));
            Assert.AreEqual(3, TestBoards.Count(b, EventKind.Matched));
        }

        [Test]
        public void ClearedCellsAreFilledFromBelowNotAbove()
        {
            var b = TestBoards.Make(6, new ScriptedSource(500, 501, 502), "RRBR....");
            b.TrySwap(2, 0, 3, 0);
            // Satır 1'deki blok satır 0'a çıktı.
            Assert.AreEqual(TestBoards.Filler(0, 1), b.Get(0, 0).Color);
            Assert.AreEqual(TestBoards.Filler(0, 13), b.Get(0, 12).Color);
            // Yeni blok en dipte doğdu.
            Assert.AreEqual(500, b.Get(0, 13).Color);
            Assert.AreEqual(502, b.Get(2, 13).Color);
            // Swap'la yer değiştiren mavi dokunulmadı.
            Assert.AreEqual(1, b.Get(3, 0).Color);

            int shiftedCol0 = 0;
            foreach (var e in b.Events)
                if (e.Kind == EventKind.Shifted && e.Col == 0)
                {
                    shiftedCol0++;
                    Assert.AreEqual(e.Row - 1, e.Row2);
                }
            Assert.AreEqual(13, shiftedCol0);
            Assert.AreEqual(3, TestBoards.Count(b, EventKind.Spawned));
        }

        [Test]
        public void RisingBlocksCanChain()
        {
            // Swap sonrası RRR temizlenir; alttan çıkan BB, sütun 3'teki B ile
            // yeni bir üçlü kurar -> zincir 2.
            var b = TestBoards.Make(6, "RRBR....", ".BB.....");
            var res = b.TrySwap(2, 0, 3, 0);
            Assert.AreEqual(6, res.Cleared);
            Assert.AreEqual(3 * 1 + 3 * 2, res.PushUnits);
            Assert.AreEqual(2, res.MaxChain);

            int chain2 = 0;
            foreach (var e in b.Events)
                if (e.Kind == EventKind.Matched && e.Chain == 2) chain2++;
            Assert.AreEqual(3, chain2);
        }

        [Test]
        public void EmergingRowResolvesMatches()
        {
            var b = TestBoards.Make(2, "R.......", "R.......", "R.......");
            var res = b.SetPlayableRows(3);
            Assert.AreEqual(3, b.PlayableRows);
            Assert.AreEqual(1, TestBoards.Count(b, EventKind.RowEmerged));
            Assert.AreEqual(3, res.Cleared);
            Assert.AreEqual(3, res.PushUnits);
        }

        [Test]
        public void LoweringPlayableRowsEmitsNothing()
        {
            var b = TestBoards.Make(6);
            var res = b.SetPlayableRows(5);
            Assert.AreEqual(5, b.PlayableRows);
            Assert.AreEqual(0, res.Cleared);
            Assert.AreEqual(0, b.Events.Count);
        }

        [Test]
        public void PlayableRowsAreClampedToLeaveAPreviewRow()
        {
            var b = TestBoards.Make(6);
            b.SetPlayableRows(99);
            Assert.AreEqual(Board.Rows - 1, b.PlayableRows);
            b.SetPlayableRows(0);
            Assert.AreEqual(1, b.PlayableRows);
        }
    }
}
