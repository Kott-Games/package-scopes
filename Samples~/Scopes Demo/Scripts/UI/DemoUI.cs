using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace Kott.Scopes.Demo
{
    /// <summary>
    ///     Builds the demo's UI Toolkit UI in code, so scenes and prefabs stay minimal. Not part of the Scopes API: real
    ///     games would author this UI as UXML and USS.
    /// </summary>
    public static class DemoUI
    {
        /// <summary>Background of panels.</summary>
        public static readonly Color PanelColor = new(0.08f, 0.09f, 0.12f, 0.92f);

        /// <summary>Default text color.</summary>
        public static readonly Color TextColor = new(0.92f, 0.93f, 0.95f);

        /// <summary>Accent for headings.</summary>
        public static readonly Color AccentColor = new(0.36f, 0.62f, 1f);

        /// <summary>
        ///     Creates a fullscreen UI document (1920×1080 reference) under <paramref name="parent" /> and returns its
        ///     root. Hide it with <see cref="SetVisible" />: deactivating the GameObject would discard the elements.
        /// </summary>
        public static VisualElement CreateDocument(string name, Transform parent, int sortingOrder)
        {
            // inactive until configured: the document creates its root when it is enabled
            GameObject documentObject = new(name);
            documentObject.SetActive(false);
            documentObject.transform.SetParent(parent, false);

            UIDocument document = documentObject.AddComponent<UIDocument>();
            document.panelSettings = Resources.Load<PanelSettings>("ScopesDemoPanel");
            document.sortingOrder = sortingOrder;
            documentObject.SetActive(true);

            VisualElement root = document.rootVisualElement;
            root.StretchToParentSize();
            root.pickingMode = PickingMode.Ignore;
            return root;
        }

        /// <summary>Shows or hides <paramref name="element" />.</summary>
        public static void SetVisible(VisualElement element, bool visible)
        {
            element.style.display = visible ? DisplayStyle.Flex : DisplayStyle.None;
        }

        /// <summary>Whether <paramref name="element" /> is shown, see <see cref="SetVisible" />.</summary>
        public static bool IsVisible(VisualElement element)
        {
            return element.style.display != DisplayStyle.None;
        }

        /// <summary>Creates a full-size panel that blocks input to everything below it.</summary>
        public static VisualElement Fullscreen(VisualElement parent, Color color)
        {
            VisualElement panel = new() { style = { backgroundColor = color } };
            panel.StretchToParentSize();
            parent.Add(panel);
            return panel;
        }

        /// <summary>
        ///     Creates a centered column of <paramref name="width" />; children stack top to bottom and the column grows
        ///     with them.
        /// </summary>
        public static VisualElement Column(VisualElement parent, float width, Color? background = null)
        {
            VisualElement column = new()
            {
                style =
                {
                    position = Position.Absolute,
                    left = Length.Percent(50f),
                    top = Length.Percent(50f),
                    translate = new Translate(Length.Percent(-50f), Length.Percent(-50f)),
                    width = width,
                    paddingLeft = 32f,
                    paddingRight = 32f,
                    paddingTop = 24f,
                    paddingBottom = 24f,
                },
            };
            if (background.HasValue)
            {
                column.style.backgroundColor = background.Value;
            }

            parent.Add(column);
            return column;
        }

        /// <summary>Creates a horizontal row whose children share its width.</summary>
        public static VisualElement Row(VisualElement parent)
        {
            VisualElement row = new() { style = { flexDirection = FlexDirection.Row } };
            parent.Add(row);
            return row;
        }

        /// <summary>Creates a rich text label.</summary>
        public static Label Label(VisualElement parent, string text, int fontSize = 32,
            TextAnchor alignment = TextAnchor.MiddleCenter)
        {
            Label label = new(text)
            {
                pickingMode = PickingMode.Ignore,
                style =
                {
                    color = TextColor,
                    fontSize = fontSize,
                    unityTextAlign = alignment,
                    whiteSpace = WhiteSpace.PreWrap,
                    marginTop = 8f,
                    marginBottom = 8f,
                },
            };
            parent.Add(label);
            return label;
        }

        /// <summary>Creates a button that invokes <paramref name="onClick" />.</summary>
        public static Button Button(VisualElement parent, string text, Action onClick, int fontSize = 32)
        {
            Button button = new(onClick)
            {
                text = text,
                // a focused button would also react to Submit (Space), which the demo uses as a game key
                focusable = false,
                style =
                {
                    fontSize = fontSize,
                    minHeight = fontSize * 2.2f,
                    flexGrow = 1f,
                    flexBasis = StyleKeyword.Auto,
                    marginTop = 8f,
                    marginBottom = 8f,
                },
            };
            parent.Add(button);
            return button;
        }

        /// <summary>Creates a horizontal progress bar; set its <c>value</c> (0–1).</summary>
        public static ProgressBar ProgressBar(VisualElement parent)
        {
            ProgressBar bar = new() { lowValue = 0f, highValue = 1f };
            parent.Add(bar);
            return bar;
        }
    }
}
