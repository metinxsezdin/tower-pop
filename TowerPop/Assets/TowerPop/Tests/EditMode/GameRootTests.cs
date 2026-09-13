using System.Collections.Generic;
using NUnit.Framework;
using TowerPop.Logic;
using UnityEngine;
using UnityEngine.EventSystems;

namespace TowerPop.Tests
{
    public class GameRootTests
    {
        const float Frame = 1f / 30f;

        GameObject go;
        GameRoot root;

        [SetUp]
        public void SetUp()
        {
            Tween.KillAll();
            go = new GameObject("game");
            root = go.AddComponent<GameRoot>();
            root.Boot();
        }

        [TearDown]
        public void TearDown()
        {
            Tween.KillAll();
            if (root.Hud != null) Object.DestroyImmediate(root.Hud.Root);
            Object.DestroyImmediate(go);
            var es = Object.FindFirstObjectByType<EventSystem>();
            if (es != null) Object.DestroyImmediate(es.gameObject);
        }

        void StartPlaying()
        {
            Assert.IsTrue(root.TrySwap(TutorialBoard.MoveCol, TutorialBoard.FromRow, TutorialBoard.MoveCol, TutorialBoard.ToRow));
            Assert.AreEqual(AdState.Playing, root.Flow.State);
        }

        void StepFor(float seconds)
        {
            for (float t = 0f; t < seconds; t += Frame) root.Step(Frame);
        }

        bool StepUntilHand(float maxSeconds)
        {
            for (float t = 0f; t < maxSeconds && !root.Hud.HandVisible; t += Frame) root.Step(Frame);
            return root.Hud.HandVisible;
        }

        /// Aynı renkli iki komşu: swap tahtayı değiştirmez, reddedilir.
        bool FindNoOpSwap(out int c1, out int r1, out int c2, out int r2)
        {
            var b = root.Board;
            for (int r = 0; r < b.PlayableRows; r++)
                for (int c = 0; c < Board.Cols; c++)
                {
                    var a = b.Get(c, r);
                    if (a.IsEmpty() || a.Special != Special.None) continue;
                    var h = b.Get(c + 1, r);
                    if (h.Color == a.Color && h.Special == Special.None) { c1 = c; r1 = r; c2 = c + 1; r2 = r; return true; }
                    if (r + 1 >= b.PlayableRows) continue;
                    var v = b.Get(c, r + 1);
                    if (v.Color == a.Color && v.Special == Special.None) { c1 = c; r1 = r; c2 = c; r2 = r + 1; return true; }
                }
            c1 = r1 = c2 = r2 = -1;
            return false;
        }

        Vector2 HudLocal(Vector3 world)
        {
            var cam = go.GetComponentInChildren<Camera>();
            var safe = (RectTransform)root.Hud.Root.transform.Find("safe");
            Vector2 local;
            RectTransformUtility.ScreenPointToLocalPointInRectangle(safe, cam.WorldToScreenPoint(world), null, out local);
            return local;
        }

        static void AssertNear(Vector2 expected, Vector2 actual, string label)
        {
            Assert.AreEqual(expected.x, actual.x, 0.5f, label + ".x");
            Assert.AreEqual(expected.y, actual.y, 0.5f, label + ".y");
        }

        [Test]
        public void BootsIntoTutorialWithHand()
        {
            Assert.AreEqual(AdState.Tutorial, root.Flow.State);
            Assert.IsTrue(root.Hud.HandVisible);
            Assert.AreEqual(3, root.Board.Get(0, 2).Color);
            root.Step(1f);
            Assert.AreEqual(6f, root.Rise.H, 1e-4f);
        }

        [Test]
        public void AdClockUsesUnclampedFrameTime()
        {
            root.Step(1f);
            Assert.AreEqual(1f, root.Flow.AdElapsed, 1e-4f);
        }

        [Test]
        public void TutorialMoveStartsRoundAndPushesTowerDown()
        {
            StartPlaying();
            Assert.Less(root.Rise.H, 6f);
            Assert.IsFalse(root.Hud.HandVisible);
        }

        [Test]
        public void TutorialHandReturnsAfterRejectedSwapFacingMoveColumn()
        {
            root.View.SetYaw(225f);
            Assert.IsFalse(root.TrySwap(0, 0, 1, 0));
            Assert.AreEqual(AdState.Tutorial, root.Flow.State);
            Assert.IsFalse(root.Hud.HandVisible, "oynanan swap eli gizlemeli");
            Assert.IsTrue(StepUntilHand(3f), "tutorial eli geri gelmedi");
            Assert.AreEqual(0f, Mathf.DeltaAngle(root.View.Yaw, 180f - TutorialBoard.MoveCol * TowerGeometry.ColumnDegrees), 0.5f);
        }

        [Test]
        public void HintHandFollowsTowerAsItRises()
        {
            StartPlaying();
            Assert.IsTrue(StepUntilHand(12f), "ipucu eli çıkmadı");
            root.Rise.Paused = true;
            float lo = Mathf.Floor(root.Rise.H);
            root.Rise.SetHeight(lo + 0.05f);
            StepFor(0.6f);
            Assert.IsTrue(root.Hud.HandVisible);
            Vector2 before = root.Hud.HandFrom;

            root.Rise.SetHeight(lo + 0.95f);
            StepFor(0.6f);
            Assert.IsTrue(root.Hud.HandVisible);
            int c1, r1, c2, r2;
            Assert.IsTrue(root.Board.FindMove(out c1, out r1, out c2, out r2));
            AssertNear(HudLocal(root.View.CellWorld(c1, r1)), root.Hud.HandFrom, "from");
            AssertNear(HudLocal(root.View.CellWorld(c2, r2)), root.Hud.HandTo, "to");
            Assert.Greater(Mathf.Abs(root.Hud.HandFrom.y - before.y), 1e-3f, "el kuleyle hareket etmedi");
        }

        [Test]
        public void HintHandHidesWhenASwapIsPlayed()
        {
            StartPlaying();
            Assert.IsTrue(StepUntilHand(12f), "ipucu eli çıkmadı");
            int c1, r1, c2, r2;
            Assert.IsTrue(FindNoOpSwap(out c1, out r1, out c2, out r2), "aynı renkli komşu yok");
            Assert.IsFalse(root.TrySwap(c1, r1, c2, r2));
            Assert.IsFalse(root.Hud.HandVisible, "reddedilen swap eli gizlemeli");

            Assert.IsTrue(StepUntilHand(12f), "ipucu yeniden kurulmadı");
            Assert.IsTrue(root.Board.FindMove(out c1, out r1, out c2, out r2));
            Assert.IsTrue(root.TrySwap(c1, r1, c2, r2));
            Assert.IsFalse(root.Hud.HandVisible);
        }

        [Test]
        public void PlayedSwapStopsHintTurn()
        {
            StartPlaying();
            root.View.SetYaw(root.View.Yaw + 22.5f);
            float y0 = root.View.Yaw;
            bool turning = false;
            for (float t = 0f; t < 12f && !turning; t += Frame)
            {
                root.Step(Frame);
                turning = Mathf.Abs(Mathf.DeltaAngle(root.View.Yaw, y0)) > 0.5f;
            }
            Assert.IsTrue(turning, "ipucu dönüşü başlamadı");

            int c1, r1, c2, r2;
            Assert.IsTrue(FindNoOpSwap(out c1, out r1, out c2, out r2), "aynı renkli komşu yok");
            root.TrySwap(c1, r1, c2, r2);
            float y1 = root.View.Yaw;
            StepFor(0.5f);
            Assert.AreEqual(y1, root.View.Yaw, 1e-3f, "ipucu dönüşü oyuncu hamlesinden sonra sürdü");
        }

        [Test]
        public void LossDuringPlaybackLeavesDebrisIntact()
        {
            StartPlaying();
            root.Step(Frame);
            root.Step(Frame);
            Assert.IsTrue(root.View.Busy);

            root.Rise.SetHeight(root.Rise.Config.CeilingH);
            root.Step(Frame);
            Assert.AreEqual(AdState.Lost, root.Flow.State);

            var worldRoot = go.transform.Find("world");
            var debris = new List<BlockView>();
            foreach (Transform child in worldRoot)
            {
                var b = child.GetComponent<BlockView>();
                if (b != null) debris.Add(b);
            }
            Assert.Greater(debris.Count, 0);

            // Her kare: Juice enkazı zemine geri kıstırdığı için yalnızca sondaki kontrol ışınlanmayı kaçırır.
            for (float t = 0f; t < 2f; t += Frame)
            {
                root.Step(Frame);
                foreach (var b in debris)
                {
                    Assert.IsTrue(b.gameObject.activeSelf, "enkaz bloğu kayboldu (t=" + t + ")");
                    Assert.AreSame(worldRoot, b.transform.parent, "enkaz bloğu kuleye döndü (t=" + t + ")");
                    Assert.Greater(b.transform.position.y, -0.05f, "enkaz bloğu zeminin altına ışınlandı (t=" + t + ")");
                }
            }
        }

        [Test]
        public void IdlePlayerLosesAndTowerCollapses()
        {
            root.TrySwap(TutorialBoard.MoveCol, TutorialBoard.FromRow, TutorialBoard.MoveCol, TutorialBoard.ToRow);
            bool sawLost = false;
            for (int i = 0; i < 60 * 30 && !sawLost; i++)
            {
                root.Step(1f / 30f);
                sawLost = root.Flow.State == AdState.Lost;
            }
            Assert.IsTrue(sawLost);
        }

        [Test]
        public void ActivePlayerSessionEndsOnEndCardWithinHardCap()
        {
            root.TrySwap(TutorialBoard.MoveCol, TutorialBoard.FromRow, TutorialBoard.MoveCol, TutorialBoard.ToRow);
            float t = 0f, nextMove = 0f;
            while (root.Flow.State != AdState.EndCard && t < 60f)
            {
                root.Step(1f / 30f);
                t += 1f / 30f;
                if (root.Flow.State == AdState.Playing && t >= nextMove && !root.View.Busy)
                {
                    int c1, r1, c2, r2;
                    if (root.Board.FindMove(out c1, out r1, out c2, out r2)) root.TrySwap(c1, r1, c2, r2);
                    nextMove = t + 0.8f;
                }
                if (root.Flow.State == AdState.RetryPrompt) root.Retry();
            }
            Assert.AreEqual(AdState.EndCard, root.Flow.State);
            Assert.LessOrEqual(root.Flow.AdElapsed, AdRules.HardCapSeconds + 0.1f);
            Assert.IsTrue(root.Hud.EndCardVisible);
        }
    }
}
