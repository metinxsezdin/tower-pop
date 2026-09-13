using NUnit.Framework;
using TowerPop.Logic;
using UnityEngine;

namespace TowerPop.Tests
{
    public class TowerViewTests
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

        void Step(int i)
        {
            if (i % 9 == 8)
            {
                board.SetPlayableRows(5 + i % 5);
                return;
            }
            int c1, r1, c2, r2;
            Assert.IsTrue(board.FindMove(out c1, out r1, out c2, out r2));
            board.TrySwap(c1, r1, c2, r2);
        }

        void AssertSync(bool checkPose)
        {
            for (int r = 0; r < Board.Rows; r++)
                for (int c = 0; c < Board.Cols; c++)
                {
                    var b = view.At(c, r);
                    Assert.IsNotNull(b, "boş hücre " + c + "," + r);
                    Assert.AreEqual(board.Get(c, r).Color, b.ColorId, "renk " + c + "," + r);
                    Assert.AreEqual(board.Get(c, r).Special, b.Special, "özel " + c + "," + r);
                    if (checkPose)
                    {
                        Assert.AreEqual(BlockView.RowY(r), b.transform.localPosition.y, 1e-3f);
                        Assert.AreEqual(1f, b.Pivot.localScale.x, 1e-3f);
                    }
                }
        }

        [Test]
        public void InitMirrorsBoard()
        {
            AssertSync(true);
            Assert.AreEqual(Board.Cols * Board.Rows, go.GetComponentsInChildren<BlockView>(false).Length);
        }

        [Test]
        public void InstantApplyStaysInSync()
        {
            for (int i = 0; i < 200; i++)
            {
                Step(i);
                view.ApplyInstant(board.Events);
                AssertSync(true);
            }
        }

        [Test]
        public void QueuedPlaybackEndsInSyncAndReturnsPopsToPool()
        {
            for (int i = 0; i < 60; i++)
            {
                Step(i);
                view.Enqueue(board.Events);
                // Oynatma bitmeden bir sonraki hamle gelebilir: yarım saniyede bir boşalt.
                for (int guard = 0; guard < 10 && view.Busy; guard++)
                {
                    Tween.Step(0.05f);
                    view.Tick(0.05f);
                }
            }
            for (int guard = 0; guard < 2000 && view.Busy; guard++)
            {
                Tween.Step(0.05f);
                view.Tick(0.05f);
            }
            Assert.IsFalse(view.Busy);
            AssertSync(true);
            Assert.AreEqual(Board.Cols * Board.Rows, go.GetComponentsInChildren<BlockView>(false).Length);
        }

        [Test]
        public void FinishPlaybackCompletesQueuedPhasesInstantly()
        {
            for (int i = 0; i < 3; i++)
            {
                Step(i);
                view.Enqueue(board.Events);
            }
            Tween.Step(0.05f);
            view.Tick(0.05f);
            Assert.IsTrue(view.Busy);

            view.FinishPlayback();

            Assert.IsFalse(view.Busy);
            AssertSync(true);
            Assert.AreEqual(Board.Cols * Board.Rows, go.GetComponentsInChildren<BlockView>(false).Length);
        }

        [Test]
        public void RowsBelowPreviewAreHidden()
        {
            view.SetHeight(6.4f);
            Assert.IsTrue(view.At(0, 5).Visible);
            Assert.IsTrue(view.At(0, 6).Visible);
            Assert.IsFalse(view.At(0, 7).Visible);
        }
    }
}
