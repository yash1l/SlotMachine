using UnityEngine;
using UnityEngine.UI;

namespace SlotMachine.UI
{
    /// <summary>Creates consistently styled UI objects for the runtime-built game canvas.</summary>
    public class SlotMachineUiFactory
    {
        readonly Font font = Resources.GetBuiltinResource<Font>("Arial.ttf");

        public GameObject CreatePanel(Transform parent, string name, Vector2 position, Vector2 size, Color color)
        {
            GameObject panel = new GameObject(name, typeof(RectTransform), typeof(Image));
            panel.transform.SetParent(parent, false);
            RectTransform rect = panel.GetComponent<RectTransform>();
            rect.anchoredPosition = position;
            rect.sizeDelta = size;
            panel.GetComponent<Image>().color = color;
            return panel;
        }

        public Text CreateText(Transform parent, string name, string value, Vector2 position, Vector2 size, int fontSize, Color color)
        {
            GameObject label = new GameObject(name, typeof(RectTransform), typeof(Text));
            label.transform.SetParent(parent, false);
            RectTransform rect = label.GetComponent<RectTransform>();
            rect.anchoredPosition = position;
            rect.sizeDelta = size;
            Text text = label.GetComponent<Text>();
            text.font = font;
            text.fontSize = fontSize;
            text.color = color;
            text.alignment = TextAnchor.MiddleCenter;
            text.horizontalOverflow = HorizontalWrapMode.Overflow;
            text.text = value;
            return text;
        }

        public Button CreateButton(Transform parent, string label, Vector2 position, Vector2 size, UnityEngine.Events.UnityAction onClick)
        {
            GameObject buttonObject = CreatePanel(parent, label, position, size, new Color(0.08f, 0.48f, 0.65f));
            Button button = buttonObject.AddComponent<Button>();
            button.onClick.AddListener(onClick);
            Text text = CreateText(buttonObject.transform, "Label", label, Vector2.zero, size, 20, Color.white);
            text.raycastTarget = false;
            return button;
        }
    }
}
