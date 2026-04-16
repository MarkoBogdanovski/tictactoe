using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace XOTicTacToe.UI
{
    public static class UIFactory
    {
        private static Font cachedFont;

        public static Canvas CreateRootCanvas(string name)
        {
            GameObject canvasObject = new GameObject(name, typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            Canvas canvas = canvasObject.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;

            CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1080f, 1920f);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0.5f;
            return canvas;
        }

        public static RectTransform CreatePanel(Transform parent, string name, Color color, Vector2 anchorMin, Vector2 anchorMax, Vector2 offsetMin, Vector2 offsetMax)
        {
            GameObject panelObject = new GameObject(name, typeof(RectTransform), typeof(Image));
            panelObject.transform.SetParent(parent, false);
            RectTransform rect = panelObject.GetComponent<RectTransform>();
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.offsetMin = offsetMin;
            rect.offsetMax = offsetMax;
            panelObject.GetComponent<Image>().color = color;
            return rect;
        }

        public static Text CreateText(Transform parent, string name, string value, int fontSize, Color color, TextAnchor alignment)
        {
            GameObject textObject = new GameObject(name, typeof(RectTransform), typeof(Text));
            textObject.transform.SetParent(parent, false);
            Text text = textObject.GetComponent<Text>();
            text.font = GetFont();
            text.text = value;
            text.fontSize = fontSize;
            text.color = color;
            text.alignment = alignment;
            text.horizontalOverflow = HorizontalWrapMode.Wrap;
            text.verticalOverflow = VerticalWrapMode.Overflow;

            RectTransform rect = text.rectTransform;
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
            return text;
        }

        public static Button CreateButton(Transform parent, string name, string label, Color backgroundColor, Color textColor, UnityAction onClick)
        {
            GameObject buttonObject = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button));
            buttonObject.transform.SetParent(parent, false);
            Image image = buttonObject.GetComponent<Image>();
            image.color = backgroundColor;

            Button button = buttonObject.GetComponent<Button>();
            button.targetGraphic = image;
            button.onClick.AddListener(onClick);

            Text text = CreateText(buttonObject.transform, "Label", label, 42, textColor, TextAnchor.MiddleCenter);
            text.resizeTextForBestFit = true;
            text.resizeTextMinSize = 20;
            text.resizeTextMaxSize = 42;
            return button;
        }

        public static Toggle CreateToggle(Transform parent, string name, string label, bool initialValue, UnityAction<bool> onChanged)
        {
            GameObject root = new GameObject(name, typeof(RectTransform));
            root.transform.SetParent(parent, false);
            HorizontalLayoutGroup layout = root.AddComponent<HorizontalLayoutGroup>();
            layout.spacing = 18f;
            layout.childForceExpandWidth = false;
            layout.childControlWidth = false;
            layout.childAlignment = TextAnchor.MiddleLeft;

            Text labelText = CreateText(root.transform, "Label", label, 34, Color.white, TextAnchor.MiddleLeft);
            LayoutElement labelLayout = labelText.gameObject.AddComponent<LayoutElement>();
            labelLayout.minWidth = 400f;

            GameObject toggleObject = new GameObject("Toggle", typeof(RectTransform), typeof(Toggle), typeof(Image));
            toggleObject.transform.SetParent(root.transform, false);
            Toggle toggle = toggleObject.GetComponent<Toggle>();
            Image background = toggleObject.GetComponent<Image>();
            background.color = initialValue ? new Color(0.22f, 0.74f, 0.48f) : new Color(0.35f, 0.35f, 0.42f);
            toggle.targetGraphic = background;

            RectTransform toggleRect = toggleObject.GetComponent<RectTransform>();
            toggleRect.sizeDelta = new Vector2(180f, 80f);

            GameObject handleObject = new GameObject("Handle", typeof(RectTransform), typeof(Image));
            handleObject.transform.SetParent(toggleObject.transform, false);
            Image handle = handleObject.GetComponent<Image>();
            handle.color = Color.white;
            RectTransform handleRect = handle.rectTransform;
            handleRect.sizeDelta = new Vector2(62f, 62f);

            void UpdateVisual(bool value)
            {
                background.color = value ? new Color(0.22f, 0.74f, 0.48f) : new Color(0.35f, 0.35f, 0.42f);
                handleRect.anchorMin = new Vector2(value ? 1f : 0f, 0.5f);
                handleRect.anchorMax = new Vector2(value ? 1f : 0f, 0.5f);
                handleRect.anchoredPosition = value ? new Vector2(-10f, 0f) : new Vector2(10f, 0f);
            }

            toggle.isOn = initialValue;
            UpdateVisual(initialValue);
            toggle.onValueChanged.AddListener(value =>
            {
                UpdateVisual(value);
                onChanged?.Invoke(value);
            });

            return toggle;
        }

        public static InputField CreateInputField(Transform parent, string placeholder, string initialValue)
        {
            GameObject root = new GameObject("InputField", typeof(RectTransform), typeof(Image), typeof(InputField));
            root.transform.SetParent(parent, false);
            root.GetComponent<Image>().color = new Color(1f, 1f, 1f, 0.12f);
            InputField input = root.GetComponent<InputField>();

            Text text = CreateText(root.transform, "Text", initialValue, 34, Color.white, TextAnchor.MiddleLeft);
            text.supportRichText = false;
            text.rectTransform.offsetMin = new Vector2(24f, 18f);
            text.rectTransform.offsetMax = new Vector2(-24f, -18f);

            Text placeholderText = CreateText(root.transform, "Placeholder", placeholder, 34, new Color(1f, 1f, 1f, 0.35f), TextAnchor.MiddleLeft);
            placeholderText.rectTransform.offsetMin = new Vector2(24f, 18f);
            placeholderText.rectTransform.offsetMax = new Vector2(-24f, -18f);

            input.textComponent = text;
            input.placeholder = placeholderText;
            input.text = initialValue;
            input.lineType = InputField.LineType.SingleLine;
            return input;
        }

        public static VerticalLayoutGroup AddVerticalLayout(GameObject target, float spacing, TextAnchor alignment = TextAnchor.UpperCenter)
        {
            VerticalLayoutGroup layout = target.AddComponent<VerticalLayoutGroup>();
            layout.spacing = spacing;
            layout.childAlignment = alignment;
            layout.childControlHeight = true;
            layout.childControlWidth = true;
            layout.childForceExpandHeight = false;
            layout.childForceExpandWidth = true;
            return layout;
        }

        public static HorizontalLayoutGroup AddHorizontalLayout(GameObject target, float spacing, TextAnchor alignment = TextAnchor.MiddleCenter)
        {
            HorizontalLayoutGroup layout = target.AddComponent<HorizontalLayoutGroup>();
            layout.spacing = spacing;
            layout.childAlignment = alignment;
            layout.childControlHeight = true;
            layout.childControlWidth = true;
            layout.childForceExpandHeight = false;
            layout.childForceExpandWidth = true;
            return layout;
        }

        public static void SetSize(RectTransform rect, float width, float height)
        {
            LayoutElement element = rect.gameObject.GetComponent<LayoutElement>() ?? rect.gameObject.AddComponent<LayoutElement>();
            if (width > 0f)
            {
                element.preferredWidth = width;
            }

            if (height > 0f)
            {
                element.preferredHeight = height;
                element.minHeight = height;
            }
        }

        private static Font GetFont()
        {
            if (cachedFont == null)
            {
                cachedFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
                if (cachedFont == null)
                {
                    cachedFont = Resources.GetBuiltinResource<Font>("Arial.ttf");
                }
            }

            return cachedFont;
        }
    }
}
