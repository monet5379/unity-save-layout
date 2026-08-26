using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem.UI;
#endif

namespace SaveLayout.Demo
{
    /// <summary>
    /// Builds title / slot / confirm / entered uGUI hierarchy at runtime.
    /// </summary>
    public static class TitleUiBuilder
    {
        static readonly Color Bg = new Color(0.05f, 0.04f, 0.05f, 0.92f);
        static readonly Color Panel = new Color(0.08f, 0.07f, 0.08f, 0.95f);
        static readonly Color Outline = new Color(0.85f, 0.85f, 0.85f, 0.55f);
        static readonly Color ButtonIdle = new Color(0.12f, 0.11f, 0.12f, 0.9f);

        public struct BuiltUi
        {
            public Canvas Canvas;
            public TitleMenuView Menu;
            public SlotSelectView Slots;
            public GameObject ConfirmRoot;
            public Text ConfirmTitle;
            public Text ConfirmBody;
            public Button ConfirmYes;
            public Button ConfirmNo;
            public Text ConfirmYesLabel;
            public Text ConfirmNoLabel;
            public GameObject EnteredRoot;
            public Text EnteredLabel;
            public Text EnteredDetail;
            public Button EnteredStartRun;
            public Text EnteredStartRunLabel;
            public Button EnteredLoot;
            public Text EnteredLootLabel;
            public Button EnteredGiveUp;
            public Text EnteredGiveUpLabel;
            public Button EnteredDie;
            public Text EnteredDieLabel;
            public Button EnteredBack;
            public Text EnteredBackLabel;
        }

        public static BuiltUi Build(Transform parent)
        {
            EnsureEventSystem();

            var canvasGo = new GameObject("TitleCanvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            canvasGo.transform.SetParent(parent, false);
            var canvas = canvasGo.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 50;
            var scaler = canvasGo.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.matchWidthOrHeight = 0.5f;

            var dim = CreateImage(canvasGo.transform, "Dim", Bg);
            StretchFull(dim.rectTransform);

            var menuRoot = CreatePanel(canvasGo.transform, "Panel_Title");
            StretchFull(menuRoot.GetComponent<RectTransform>());
            var logo = CreateText(menuRoot.transform, "Logo", 56, TextAnchor.MiddleCenter);
            SetAnchored(logo.rectTransform, new Vector2(0.5f, 0.78f), new Vector2(900, 80));
            var startLabel = CreateText(menuRoot.transform, "StartLabel", 36, TextAnchor.MiddleCenter);
            SetAnchored(startLabel.rectTransform, new Vector2(0.5f, 0.48f), new Vector2(600, 50));
            var startBtn = CreateInvisibleButton(startLabel.gameObject);
            var quitLabel = CreateText(menuRoot.transform, "QuitLabel", 36, TextAnchor.MiddleCenter);
            SetAnchored(quitLabel.rectTransform, new Vector2(0.5f, 0.38f), new Vector2(600, 50));
            var quitBtn = CreateInvisibleButton(quitLabel.gameObject);

            var menu = menuRoot.AddComponent<TitleMenuView>();
            menu.Bind(menuRoot, logo, startLabel, quitLabel, startBtn, quitBtn);

            var slotsRoot = CreatePanel(canvasGo.transform, "Panel_Slots");
            StretchFull(slotsRoot.GetComponent<RectTransform>());
            slotsRoot.SetActive(false);
            var header = CreateText(slotsRoot.transform, "Header", 42, TextAnchor.MiddleCenter);
            SetAnchored(header.rectTransform, new Vector2(0.5f, 0.82f), new Vector2(800, 60));

            var row = new GameObject("Row_Slots", typeof(RectTransform), typeof(HorizontalLayoutGroup));
            row.transform.SetParent(slotsRoot.transform, false);
            var rowRt = row.GetComponent<RectTransform>();
            SetAnchored(rowRt, new Vector2(0.5f, 0.48f), new Vector2(1400, 420));
            var hlg = row.GetComponent<HorizontalLayoutGroup>();
            hlg.spacing = 40;
            hlg.childAlignment = TextAnchor.MiddleCenter;
            hlg.childForceExpandWidth = true;
            hlg.childForceExpandHeight = true;
            hlg.padding = new RectOffset(20, 20, 10, 10);

            var slotCount = SaveLayoutConfig.SlotCount;
            var cards = new SlotCardView[slotCount];
            for (var i = 0; i < slotCount; i++)
                cards[i] = CreateSlotCard(row.transform, i);

            var backLabel = CreateText(slotsRoot.transform, "BackLabel", 28, TextAnchor.MiddleCenter);
            SetAnchored(backLabel.rectTransform, new Vector2(0.5f, 0.12f), new Vector2(400, 48));
            var backBtn = CreateInvisibleButton(backLabel.gameObject);

            var slots = slotsRoot.AddComponent<SlotSelectView>();
            slots.Bind(slotsRoot, header, backBtn, backLabel, cards);

            var confirmRoot = CreatePanel(canvasGo.transform, "Panel_ConfirmDelete");
            StretchFull(confirmRoot.GetComponent<RectTransform>());
            confirmRoot.SetActive(false);
            var modal = CreateImage(confirmRoot.transform, "Modal", Panel);
            SetAnchored(modal.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(520, 260));
            AddOutline(modal.gameObject, Outline);
            var confirmTitle = CreateText(modal.transform, "ConfirmTitle", 32, TextAnchor.MiddleCenter);
            SetAnchored(confirmTitle.rectTransform, new Vector2(0.5f, 0.72f), new Vector2(460, 48));
            var confirmBody = CreateText(modal.transform, "ConfirmBody", 22, TextAnchor.MiddleCenter);
            SetAnchored(confirmBody.rectTransform, new Vector2(0.5f, 0.48f), new Vector2(460, 60));
            var yesGo = CreateSolidButton(modal.transform, "Yes", new Vector2(0.32f, 0.22f), out var yesLabel);
            var noGo = CreateSolidButton(modal.transform, "No", new Vector2(0.68f, 0.22f), out var noLabel);

            var enteredRoot = CreatePanel(canvasGo.transform, "Panel_Entered");
            StretchFull(enteredRoot.GetComponent<RectTransform>());
            enteredRoot.SetActive(false);
            var enteredLabel = CreateText(enteredRoot.transform, "EnteredLabel", 40, TextAnchor.MiddleCenter);
            SetAnchored(enteredLabel.rectTransform, new Vector2(0.5f, 0.82f), new Vector2(800, 60));
            var enteredDetail = CreateText(enteredRoot.transform, "EnteredDetail", 20, TextAnchor.UpperCenter);
            SetAnchored(enteredDetail.rectTransform, new Vector2(0.5f, 0.58f), new Vector2(900, 220));
            enteredDetail.horizontalOverflow = HorizontalWrapMode.Wrap;
            enteredDetail.verticalOverflow = VerticalWrapMode.Overflow;

            var startRunGo = CreateSolidButton(enteredRoot.transform, "StartRun", new Vector2(0.2f, 0.28f), out var startRunLabel, new Vector2(200, 44));
            var lootGo = CreateSolidButton(enteredRoot.transform, "Loot", new Vector2(0.4f, 0.28f), out var lootLabel, new Vector2(200, 44));
            var giveUpGo = CreateSolidButton(enteredRoot.transform, "GiveUp", new Vector2(0.6f, 0.28f), out var giveUpLabel, new Vector2(200, 44));
            var dieGo = CreateSolidButton(enteredRoot.transform, "Die", new Vector2(0.8f, 0.28f), out var dieLabel, new Vector2(200, 44));

            var enteredBackLabel = CreateText(enteredRoot.transform, "EnteredBackLabel", 28, TextAnchor.MiddleCenter);
            SetAnchored(enteredBackLabel.rectTransform, new Vector2(0.5f, 0.12f), new Vector2(500, 48));
            var enteredBackBtn = CreateInvisibleButton(enteredBackLabel.gameObject);

            return new BuiltUi
            {
                Canvas = canvas,
                Menu = menu,
                Slots = slots,
                ConfirmRoot = confirmRoot,
                ConfirmTitle = confirmTitle,
                ConfirmBody = confirmBody,
                ConfirmYes = yesGo.GetComponent<Button>(),
                ConfirmNo = noGo.GetComponent<Button>(),
                ConfirmYesLabel = yesLabel,
                ConfirmNoLabel = noLabel,
                EnteredRoot = enteredRoot,
                EnteredLabel = enteredLabel,
                EnteredDetail = enteredDetail,
                EnteredStartRun = startRunGo.GetComponent<Button>(),
                EnteredStartRunLabel = startRunLabel,
                EnteredLoot = lootGo.GetComponent<Button>(),
                EnteredLootLabel = lootLabel,
                EnteredGiveUp = giveUpGo.GetComponent<Button>(),
                EnteredGiveUpLabel = giveUpLabel,
                EnteredDie = dieGo.GetComponent<Button>(),
                EnteredDieLabel = dieLabel,
                EnteredBack = enteredBackBtn,
                EnteredBackLabel = enteredBackLabel
            };
        }

        static SlotCardView CreateSlotCard(Transform parent, int index)
        {
            var go = new GameObject($"SlotCard_{index}", typeof(RectTransform), typeof(Image), typeof(Button), typeof(LayoutElement));
            go.transform.SetParent(parent, false);
            var image = go.GetComponent<Image>();
            image.color = ButtonIdle;
            AddOutline(go, Outline);
            var layout = go.GetComponent<LayoutElement>();
            layout.preferredWidth = 360;
            layout.preferredHeight = 400;
            layout.flexibleWidth = 1;

            var body = CreateText(go.transform, "Body", 24, TextAnchor.MiddleCenter);
            SetAnchored(body.rectTransform, new Vector2(0.5f, 0.55f), new Vector2(300, 200));
            body.horizontalOverflow = HorizontalWrapMode.Wrap;
            body.verticalOverflow = VerticalWrapMode.Overflow;

            var number = CreateText(go.transform, "Number", 36, TextAnchor.LowerLeft);
            var numRt = number.rectTransform;
            numRt.anchorMin = new Vector2(0f, 0f);
            numRt.anchorMax = new Vector2(0f, 0f);
            numRt.pivot = new Vector2(0f, 0f);
            numRt.anchoredPosition = new Vector2(18, 14);
            numRt.sizeDelta = new Vector2(80, 48);

            var deleteGo = CreateSolidButton(go.transform, "Delete", new Vector2(0.5f, 0.08f), out var deleteLabel, new Vector2(160, 36));
            deleteLabel.text = "DELETE";
            deleteLabel.fontSize = 18;
            var deleteRt = deleteGo.GetComponent<RectTransform>();
            deleteRt.anchorMin = new Vector2(0.5f, 0.08f);
            deleteRt.anchorMax = new Vector2(0.5f, 0.08f);

            var card = go.AddComponent<SlotCardView>();
            card.Bind(go, index, body, number, go.GetComponent<Button>(), deleteGo.GetComponent<Button>());
            return card;
        }

        static void EnsureEventSystem()
        {
            if (Object.FindFirstObjectByType<EventSystem>() != null)
                return;

            var es = new GameObject("EventSystem", typeof(EventSystem));
#if ENABLE_INPUT_SYSTEM
            es.AddComponent<InputSystemUIInputModule>();
#else
            es.AddComponent<StandaloneInputModule>();
#endif
        }

        static GameObject CreatePanel(Transform parent, string name)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            return go;
        }

        static Image CreateImage(Transform parent, string name, Color color)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image));
            go.transform.SetParent(parent, false);
            var img = go.GetComponent<Image>();
            img.color = color;
            img.raycastTarget = true;
            return img;
        }

        static Text CreateText(Transform parent, string name, int fontSize, TextAnchor alignment)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Text));
            go.transform.SetParent(parent, false);
            var text = go.GetComponent<Text>();
            text.font = OsOrBuiltinFont.Resolve();
            text.fontSize = fontSize;
            text.alignment = alignment;
            text.color = Color.white;
            text.horizontalOverflow = HorizontalWrapMode.Overflow;
            text.verticalOverflow = VerticalWrapMode.Overflow;
            text.raycastTarget = false;
            return text;
        }

        static Button CreateInvisibleButton(GameObject target)
        {
            // Text is a Graphic; do not add Image on the same GO (Unity 6 ugui).
            var text = target.GetComponent<Text>();
            Graphic graphic = text != null
                ? (Graphic)text
                : target.GetComponent<Image>() ?? CreateTransparentImage(target);

            graphic.raycastTarget = true;
            var btn = target.GetComponent<Button>() ?? target.AddComponent<Button>();
            btn.targetGraphic = graphic;
            var colors = btn.colors;
            colors.highlightedColor = Color.white;
            colors.pressedColor = new Color(0.85f, 0.85f, 0.85f);
            colors.selectedColor = Color.white;
            btn.colors = colors;
            return btn;
        }

        static Image CreateTransparentImage(GameObject target)
        {
            var img = target.AddComponent<Image>();
            img.color = new Color(0, 0, 0, 0);
            return img;
        }

        static GameObject CreateSolidButton(
            Transform parent,
            string name,
            Vector2 anchor,
            out Text label,
            Vector2? size = null)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button));
            go.transform.SetParent(parent, false);
            var img = go.GetComponent<Image>();
            img.color = ButtonIdle;
            AddOutline(go, Outline);
            SetAnchored(go.GetComponent<RectTransform>(), anchor, size ?? new Vector2(160, 44));
            label = CreateText(go.transform, "Label", 22, TextAnchor.MiddleCenter);
            StretchFull(label.rectTransform);
            label.raycastTarget = false;
            return go;
        }

        static void AddOutline(GameObject go, Color color)
        {
            var outline = go.GetComponent<Outline>() ?? go.AddComponent<Outline>();
            outline.effectColor = color;
            outline.effectDistance = new Vector2(1.5f, -1.5f);
        }

        static void StretchFull(RectTransform rt)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
        }

        static void SetAnchored(RectTransform rt, Vector2 anchor, Vector2 size)
        {
            rt.anchorMin = anchor;
            rt.anchorMax = anchor;
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = Vector2.zero;
            rt.sizeDelta = size;
        }
    }
}
