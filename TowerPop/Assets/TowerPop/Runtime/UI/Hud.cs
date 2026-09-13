using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace TowerPop
{
    public sealed class Hud
    {
        const float BarInner = 226f;

        sealed class FloaterItem { public RectTransform Rect; public Text Text; public float Age; public bool Alive; }

        public GameObject Root { get; private set; }
        public float DangerFill { get; private set; }
        public bool HandVisible { get { return hand.gameObject.activeSelf; } }
        public Vector2 HandFrom { get { return handFrom; } }
        public Vector2 HandTo { get { return handTo; } }
        public bool EndCardVisible { get { return endCard.activeSelf; } }
        public int ActiveFloaters
        {
            get { int n = 0; for (int i = 0; i < floaters.Count; i++) if (floaters[i].Alive) n++; return n; }
        }

        readonly Camera worldCamera;
        readonly Font font;
        readonly RectTransform canvasRect, safe;
        readonly Text level, timer, banner, combo;
        readonly RectTransform barFill;
        readonly Image barFillImage;
        readonly GameObject bannerRoot, endCard, retry;
        readonly RectTransform hand, handArrow;
        readonly List<FloaterItem> floaters = new List<FloaterItem>(8);
        Rect lastSafe;
        Vector2 handFrom, handTo;
        float handTime;
        Tw comboTween;
        // Kurulumda saklanır: Playworks'te transform.Find düz Transform döndürüyor, (RectTransform) cast'i patlıyor.
        Button retryButton, ctaButton;
        RectTransform retryRect, ctaRect, endPanel;
        Text endSubtitle;

        public Hud(Camera camera)
        {
            worldCamera = camera;
            // Playworks'te GetBuiltinResource uygulanmamış; font Resources'tan (luna.json includes).
            font = Resources.Load<Font>("Fonts/Fredoka-Bold");
            EnsureEventSystem();

            Root = new GameObject("hud");
            var canvas = Root.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 10;
            var scaler = Root.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1080f, 1920f);
            scaler.matchWidthOrHeight = 0.5f;
            Root.AddComponent<GraphicRaycaster>();
            canvasRect = (RectTransform)Root.transform;

            safe = NewRect("safe", canvasRect);
            Stretch(safe);

            // Üst hap
            var pill = Panel("pill", safe, UiSprites.Rounded, Palette.UiCream, new Vector2(0.5f, 1f), new Vector2(0f, -150f), new Vector2(860f, 136f));
            var chip = Panel("level_chip", pill, UiSprites.Rounded, new Color(0.91f, 0.84f, 0.78f), new Vector2(0.5f, 0.5f), new Vector2(-270f, 0f), new Vector2(270f, 88f));
            level = Label("level", chip, "LEVEL 3", 50, Palette.UiBrown);
            var timerRect = NewRect("timer_box", pill);
            timerRect.anchoredPosition = new Vector2(0f, 0f);
            timerRect.sizeDelta = new Vector2(260f, 120f);
            timer = Label("timer", timerRect, "0:45", 92, Palette.UiBrown);
            var bar = Panel("danger_bar", pill, UiSprites.Rounded, new Color(0.35f, 0.22f, 0.24f), new Vector2(0.5f, 0.5f), new Vector2(262f, 0f), new Vector2(250f, 68f));
            barFill = Panel("fill", bar, UiSprites.Rounded, Palette.DangerLow, new Vector2(0f, 0.5f), new Vector2(12f, 0f), new Vector2(BarInner, 46f));
            barFill.pivot = new Vector2(0f, 0.5f);
            barFillImage = barFill.GetComponent<Image>();

            // Alt banner
            var bannerRect = Panel("banner", safe, UiSprites.Rounded, Palette.UiCream, new Vector2(0.5f, 0f), new Vector2(0f, 150f), new Vector2(920f, 160f));
            bannerRoot = bannerRect.gameObject;
            banner = Label("text", bannerRect, "SWIPE TO MATCH!", 76, Palette.UiBrown);

            // Kombo
            var comboRect = NewRect("combo", safe);
            comboRect.anchoredPosition = new Vector2(0f, 420f);
            comboRect.sizeDelta = new Vector2(800f, 160f);
            combo = Label("text", comboRect, "", 110, Color.white);
            combo.gameObject.AddComponent<Outline>().effectDistance = new Vector2(5f, -5f);
            combo.gameObject.SetActive(false);

            // El işareti
            handArrow = Panel("hand_arrow", safe, UiSprites.Arrow, Color.white, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(260f, 130f));
            handArrow.GetComponent<Image>().raycastTarget = false;
            hand = Panel("hand", safe, UiSprites.Hand, Color.white, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(150f, 188f));
            hand.pivot = new Vector2(0.5f, 0.85f);
            hand.gameObject.AddComponent<Outline>().effectDistance = new Vector2(3f, -3f);
            hand.GetComponent<Image>().raycastTarget = false;
            HideHand();

            // +N havuzu
            for (int i = 0; i < 8; i++)
            {
                var r = NewRect("floater", safe);
                r.sizeDelta = new Vector2(300f, 120f);
                var t = Label("text", r, "", 84, Color.white);
                t.gameObject.AddComponent<Outline>().effectDistance = new Vector2(4f, -4f);
                r.gameObject.SetActive(false);
                floaters.Add(new FloaterItem { Rect = r, Text = t });
            }

            retry = BuildRetry();
            endCard = BuildEndCard();
            ApplySafeArea();
        }

        public static string FormatTime(float seconds)
        {
            int s = Mathf.Max(0, Mathf.CeilToInt(seconds - 1e-3f));
            return (s / 60) + ":" + (s % 60).ToString("00");
        }

        public void SetLevel(string text) { level.text = text; }
        public void SetTimer(float seconds) { timer.text = FormatTime(seconds); }

        public void SetDanger(float danger)
        {
            DangerFill = Mathf.Clamp01(danger);
            barFill.sizeDelta = new Vector2(Mathf.Max(46f, BarInner * DangerFill), barFill.sizeDelta.y);
            barFillImage.color = Color.Lerp(Palette.DangerLow, Palette.DangerHigh, DangerFill);
            barFill.gameObject.SetActive(DangerFill > 0.001f);
        }

        public void ShowBanner(string text) { banner.text = text; bannerRoot.SetActive(true); }
        public void HideBanner() { bannerRoot.SetActive(false); }

        public void ShowHand(Vector2 screenFrom, Vector2 screenTo)
        {
            SetHandPoints(screenFrom, screenTo);
            handTime = 0f;
            hand.gameObject.SetActive(true);
            handArrow.gameObject.SetActive(true);
        }

        /// Görünen eli yeni ekran noktalarına taşır; kaydırma animasyonunun fazını (handTime) korur.
        public void UpdateHand(Vector2 screenFrom, Vector2 screenTo)
        {
            SetHandPoints(screenFrom, screenTo);
        }

        void SetHandPoints(Vector2 screenFrom, Vector2 screenTo)
        {
            handFrom = ScreenToLocal(screenFrom);
            handTo = ScreenToLocal(screenTo);
            Vector2 mid = (handFrom + handTo) * 0.5f;
            handArrow.anchoredPosition = mid + new Vector2(0f, 90f);
            handArrow.localRotation = Quaternion.FromToRotation(Vector3.right, (Vector3)(handTo - handFrom));
        }

        public void HideHand()
        {
            hand.gameObject.SetActive(false);
            handArrow.gameObject.SetActive(false);
        }

        public void Floater(Vector3 world, string text)
        {
            FloaterItem item = null;
            for (int i = 0; i < floaters.Count && item == null; i++) if (!floaters[i].Alive) item = floaters[i];
            if (item == null) item = floaters[0];
            item.Alive = true;
            item.Age = 0f;
            item.Text.text = text;
            item.Rect.anchoredPosition = ScreenToLocal(worldCamera.WorldToScreenPoint(world));
            item.Rect.localScale = Vector3.one;
            item.Rect.gameObject.SetActive(true);
        }

        public void Combo(int chain)
        {
            if (chain < 2) return;
            combo.text = "COMBO x" + chain;
            combo.color = Palette.Blocks[(chain - 2) % Palette.Blocks.Length];
            combo.gameObject.SetActive(true);
            var rect = combo.rectTransform;
            if (comboTween != null) comboTween.Kill();
            comboTween = Tween.Run(0.9f, k =>
            {
                float s = k < 0.2f ? Mathf.Lerp(0.4f, 1.15f, k / 0.2f) : Mathf.Lerp(1.15f, 1f, (k - 0.2f) / 0.8f);
                rect.localScale = Vector3.one * s;
            }, () => combo.gameObject.SetActive(false), Ease.Linear);
        }

        public void ShowRetry(Action onRetry)
        {
            retryButton.onClick.RemoveAllListeners();
            retryButton.onClick.AddListener(() => { retry.SetActive(false); onRetry(); });
            retry.SetActive(true);
            Pulse(retryRect);
        }

        public void ShowEndCard(bool won, Action onCta)
        {
            HideHand();
            HideBanner();
            retry.SetActive(false);
            endSubtitle.text = won ? "ROBOT RESCUED!" : "SO CLOSE!";
            ctaButton.onClick.RemoveAllListeners();
            ctaButton.onClick.AddListener(() => onCta());
            endCard.SetActive(true);
            Tween.Run(0.45f, k => endPanel.localScale = Vector3.one * Mathf.LerpUnclamped(0.6f, 1f, k), null, Ease.OutBack);
            Pulse(ctaRect);
        }

        public void Tick(float dt)
        {
            if (Screen.safeArea != lastSafe) ApplySafeArea();

            if (hand.gameObject.activeSelf)
            {
                handTime = (handTime + dt) % 1.2f;
                float k = Mathf.Clamp01((handTime - 0.2f) / 0.7f);
                k = k * k * (3f - 2f * k);
                hand.anchoredPosition = Vector2.Lerp(handFrom, handTo, k);
                float press = handTime < 0.2f ? handTime / 0.2f : (handTime > 0.9f ? 1f - (handTime - 0.9f) / 0.3f : 1f);
                hand.localScale = Vector3.one * (1f - 0.12f * press);
            }

            for (int i = 0; i < floaters.Count; i++)
            {
                var f = floaters[i];
                if (!f.Alive) continue;
                f.Age += dt;
                if (f.Age >= 1f) { f.Alive = false; f.Rect.gameObject.SetActive(false); continue; }
                f.Rect.anchoredPosition += new Vector2(0f, 220f * dt);
                f.Rect.localScale = Vector3.one * (f.Age < 0.15f ? Mathf.Lerp(0.5f, 1.2f, f.Age / 0.15f) : 1.2f - 0.2f * f.Age);
                var c = f.Text.color;
                c.a = f.Age < 0.6f ? 1f : 1f - (f.Age - 0.6f) / 0.4f;
                f.Text.color = c;
            }
        }

        void Pulse(RectTransform rect)
        {
            Tween.Run(1.2f, k => { if (rect != null) rect.localScale = Vector3.one * (1f + Mathf.Sin(k * Mathf.PI * 2f) * 0.04f); }, () => { if (rect != null && rect.gameObject.activeInHierarchy) Pulse(rect); else if (rect != null) rect.localScale = Vector3.one; }, Ease.Linear);
        }

        GameObject BuildRetry()
        {
            var root = NewRect("retry", safe);
            Stretch(root);
            var dim = root.gameObject.AddComponent<Image>();
            dim.color = new Color(0f, 0f, 0f, 0.45f);
            var panel = NewRect("panel", root);
            panel.sizeDelta = new Vector2(800f, 400f);
            retryRect = Button(panel, "retry", "TRY AGAIN", Palette.Blocks[1], new Vector2(0f, 0f));
            retryButton = retryRect.GetComponent<Button>();
            root.gameObject.SetActive(false);
            return root.gameObject;
        }

        GameObject BuildEndCard()
        {
            var root = NewRect("endcard", safe);
            Stretch(root);
            var dim = root.gameObject.AddComponent<Image>();
            dim.color = new Color(0.05f, 0.05f, 0.12f, 0.6f);
            var panel = Panel("panel", root, UiSprites.Rounded, Palette.UiCream, new Vector2(0.5f, 0.5f), new Vector2(0f, 40f), new Vector2(920f, 980f));
            var titleRect = NewRect("title", panel);
            titleRect.anchoredPosition = new Vector2(0f, 270f);
            titleRect.sizeDelta = new Vector2(880f, 220f);
            var title = Label("text", titleRect, "TOWER POP", 150, Palette.Blocks[0]);
            title.gameObject.AddComponent<Outline>().effectDistance = new Vector2(6f, -6f);
            var sub = Label("subtitle", panel, "", 70, Palette.UiBrown);
            sub.rectTransform.anchorMin = new Vector2(0.5f, 0.5f);
            sub.rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
            sub.rectTransform.anchoredPosition = new Vector2(0f, 60f);
            sub.rectTransform.sizeDelta = new Vector2(880f, 120f);
            endPanel = panel;
            endSubtitle = sub;
            ctaRect = Button(panel, "cta", "PLAY NOW", Palette.Blocks[3], new Vector2(0f, -230f));
            ctaButton = ctaRect.GetComponent<Button>();
            root.gameObject.SetActive(false);
            return root.gameObject;
        }

        RectTransform Button(RectTransform parent, string name, string text, Color color, Vector2 pos)
        {
            var rect = Panel(name, parent, UiSprites.Rounded, color, new Vector2(0.5f, 0.5f), pos, new Vector2(660f, 180f));
            rect.gameObject.AddComponent<Button>().targetGraphic = rect.GetComponent<Image>();
            var label = Label("label", rect, text, 84, Color.white);
            label.gameObject.AddComponent<Outline>().effectDistance = new Vector2(3f, -3f);
            return rect;
        }

        void ApplySafeArea()
        {
            lastSafe = Screen.safeArea;
            if (Screen.width <= 0 || Screen.height <= 0) return;
            safe.anchorMin = new Vector2(lastSafe.xMin / Screen.width, lastSafe.yMin / Screen.height);
            safe.anchorMax = new Vector2(lastSafe.xMax / Screen.width, lastSafe.yMax / Screen.height);
        }

        Vector2 ScreenToLocal(Vector2 screen)
        {
            Vector2 local;
            RectTransformUtility.ScreenPointToLocalPointInRectangle(safe, screen, null, out local);
            return local;
        }

        static void EnsureEventSystem()
        {
            // Playworks derleyicisinin UnityEngine'inde FindFirstObjectByType yok; Unity 6 eskisini obsolete sayar.
#pragma warning disable 0618
            if (UnityEngine.Object.FindObjectOfType<EventSystem>() != null) return;
#pragma warning restore 0618
            var go = new GameObject("EventSystem");
            go.AddComponent<EventSystem>();
            go.AddComponent<StandaloneInputModule>();
        }

        static RectTransform NewRect(string name, Transform parent)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            return (RectTransform)go.transform;
        }

        static void Stretch(RectTransform r)
        {
            r.anchorMin = Vector2.zero;
            r.anchorMax = Vector2.one;
            r.offsetMin = Vector2.zero;
            r.offsetMax = Vector2.zero;
        }

        static RectTransform Panel(string name, Transform parent, Sprite sprite, Color color, Vector2 anchor, Vector2 pos, Vector2 size)
        {
            var r = NewRect(name, parent);
            r.anchorMin = anchor;
            r.anchorMax = anchor;
            r.anchoredPosition = pos;
            r.sizeDelta = size;
            var img = r.gameObject.AddComponent<Image>();
            img.sprite = sprite;
            img.type = sprite.border.sqrMagnitude > 0f ? Image.Type.Sliced : Image.Type.Simple;
            img.color = color;
            return r;
        }

        Text Label(string name, Transform parent, string text, int size, Color color)
        {
            var r = NewRect(name, parent);
            Stretch(r);
            var t = r.gameObject.AddComponent<Text>();
            t.font = font;
            t.fontStyle = FontStyle.Normal; // Fredoka-Bold zaten kalın; sahte bold ekleme.
            t.fontSize = size;
            t.alignment = TextAnchor.MiddleCenter;
            t.horizontalOverflow = HorizontalWrapMode.Overflow;
            t.verticalOverflow = VerticalWrapMode.Overflow;
            t.color = color;
            t.text = text;
            t.raycastTarget = false;
            return t;
        }
    }
}
