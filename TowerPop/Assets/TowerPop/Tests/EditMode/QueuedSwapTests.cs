using NUnit.Framework;
using TowerPop.Logic;
using UnityEngine;

namespace TowerPop.Tests
{
    public class QueuedSwapTests
    {
        GameObject go;
        TowerView view;
        Board board;

        [SetUp]
        public void SetUp()
        {
            Tween.KillAll();
            board = new Board(new Feeder(3u), 8, 3u);
            board.FillEmpty();
            board.Stabilize();
            go = new GameObject("tower");
            view = go.AddComponent<TowerView>();
            view.Init(board, 0f);
        }

        [TearDown]
        public void TearDown()
        {
            Tween.KillAll();
            Object.DestroyImmediate(go);
        }

        [Test]
        public void UntouchedBlocksStayValid()
        {
            var a = view.At(2, 1);
            var b = view.At(3, 1);
            Assert.IsTrue(QueuedSwap.IsStillValid(view, 2, 1, a, a.Generation, 3, 1, b, b.Generation));
        }

        [Test]
        public void PlaybackThatMovesTheBlocksDropsTheSwap()
        {
            int c1, r1, c2, r2;
            Assert.IsTrue(board.FindMove(out c1, out r1, out c2, out r2));
            var a = view.At(c1, r1);
            var b = view.At(c2, r2);
            int ga = a.Generation, gb = b.Generation;

            board.TrySwap(c1, r1, c2, r2);
            view.ApplyInstant(board.Events);

            Assert.IsFalse(QueuedSwap.IsStillValid(view, c1, r1, a, ga, c2, r2, b, gb));
        }

        [Test]
        public void RecycledBlockInSameCellDropsTheSwap()
        {
            var a = view.At(0, 0);
            var b = view.At(0, 1);
            int ga = a.Generation;
            a.Generation++; // havuzdan yeniden alınıp aynı hücreye konmuş gibi
            Assert.IsFalse(QueuedSwap.IsStillValid(view, 0, 0, a, ga, 0, 1, b, b.Generation));
        }

        [Test]
        public void MissingBlockDropsTheSwap()
        {
            var b = view.At(0, 1);
            Assert.IsFalse(QueuedSwap.IsStillValid(view, 0, 0, null, -1, 0, 1, b, b.Generation));
        }
    }
}
