using NUnit.Framework;
using TowerPop.Logic;
using UnityEngine;
using UnityEngine.EventSystems;

namespace TowerPop.Tests
{
    public class GameRootTests
    {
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
        public void TutorialMoveStartsRoundAndPushesTowerDown()
        {
            Assert.IsTrue(root.TrySwap(TutorialBoard.MoveCol, TutorialBoard.FromRow, TutorialBoard.MoveCol, TutorialBoard.ToRow));
            Assert.AreEqual(AdState.Playing, root.Flow.State);
            Assert.Less(root.Rise.H, 6f);
            Assert.IsFalse(root.Hud.HandVisible);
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
