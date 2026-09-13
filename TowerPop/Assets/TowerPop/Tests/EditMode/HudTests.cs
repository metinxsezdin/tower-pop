using NUnit.Framework;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace TowerPop.Tests
{
    public class HudTests
    {
        GameObject camGo;
        Hud hud;

        [SetUp]
        public void SetUp()
        {
            Tween.KillAll();
            camGo = new GameObject("cam");
            var cam = camGo.AddComponent<Camera>();
            camGo.transform.position = new Vector3(0f, 0f, -10f);
            hud = new Hud(cam);
        }

        [TearDown]
        public void TearDown()
        {
            Tween.KillAll();
            Object.DestroyImmediate(hud.Root);
            Object.DestroyImmediate(camGo);
            var es = Object.FindFirstObjectByType<EventSystem>();
            if (es != null) Object.DestroyImmediate(es.gameObject);
        }

        [Test]
        public void TimerRoundsUpToWholeSeconds()
        {
            Assert.AreEqual("0:45", Hud.FormatTime(45f));
            Assert.AreEqual("0:42", Hud.FormatTime(41.2f));
            Assert.AreEqual("1:05", Hud.FormatTime(64.01f));
            Assert.AreEqual("0:00", Hud.FormatTime(-3f));
        }

        [Test]
        public void DangerBarFillsProportionally()
        {
            hud.SetDanger(0.5f);
            Assert.AreEqual(0.5f, hud.DangerFill, 1e-4f);
            hud.SetDanger(2f);
            Assert.AreEqual(1f, hud.DangerFill, 1e-4f);
        }

        [Test]
        public void FloatersExpire()
        {
            hud.Floater(Vector3.zero, "+3");
            hud.Floater(Vector3.zero, "+6");
            Assert.AreEqual(2, hud.ActiveFloaters);
            for (int i = 0; i < 100; i++) { hud.Tick(0.02f); Tween.Step(0.02f); }
            Assert.AreEqual(0, hud.ActiveFloaters);
        }

        [Test]
        public void EndCardCtaInvokesCallback()
        {
            bool clicked = false;
            hud.ShowEndCard(true, () => clicked = true);
            Assert.IsTrue(hud.EndCardVisible);
            var button = hud.Root.transform.Find("safe/endcard/panel/cta").GetComponent<Button>();
            button.onClick.Invoke();
            Assert.IsTrue(clicked);
        }

        [Test]
        public void UpdateHandMovesTargetsWithoutRestartingAnimation()
        {
            hud.ShowHand(new Vector2(100f, 100f), new Vector2(100f, 300f));
            hud.Tick(0.55f); // yolun ortası: k = (0.55 − 0.2) / 0.7 = 0.5
            Vector2 from0 = hud.HandFrom;

            hud.UpdateHand(new Vector2(260f, 180f), new Vector2(260f, 380f));
            hud.Tick(0f);

            Assert.Greater((hud.HandFrom - from0).magnitude, 1e-3f, "hedef güncellenmedi");
            var hand = (RectTransform)hud.Root.transform.Find("safe/hand");
            Vector2 mid = Vector2.Lerp(hud.HandFrom, hud.HandTo, 0.5f);
            Assert.AreEqual(mid.x, hand.anchoredPosition.x, 0.05f, "animasyon fazı sıfırlandı");
            Assert.AreEqual(mid.y, hand.anchoredPosition.y, 0.05f, "animasyon fazı sıfırlandı");
        }

        [Test]
        public void HudCreatesEventSystemOnce()
        {
            var second = new Hud(camGo.GetComponent<Camera>());
            Assert.AreEqual(1, Object.FindObjectsByType<EventSystem>(FindObjectsSortMode.None).Length);
            Object.DestroyImmediate(second.Root);
        }

        [Test]
        public void CtaPulsesWhileEndCardIsVisible()
        {
            // HUD kurulduktan uzun süre sonra gösterilse bile nabız oynamalı.
            for (int i = 0; i < 150; i++) Tween.Step(0.02f);
            hud.ShowEndCard(false, () => { });
            var cta = (RectTransform)hud.Root.transform.Find("safe/endcard/panel/cta");
            float maxDev = 0f;
            for (int i = 0; i < 200; i++)
            {
                Tween.Step(0.02f);
                maxDev = Mathf.Max(maxDev, Mathf.Abs(cta.localScale.x - 1f));
                if (i == 120) Assert.Greater(maxDev, 0.02f, "ilk nabız yok");
            }
            // 4 sn sonra hâlâ nabız atıyor (tekrarlıyor).
            float lateDev = 0f;
            for (int i = 0; i < 60; i++)
            {
                Tween.Step(0.02f);
                lateDev = Mathf.Max(lateDev, Mathf.Abs(cta.localScale.x - 1f));
            }
            Assert.Greater(lateDev, 0.02f, "nabız tekrarlamıyor");
        }
    }
}
