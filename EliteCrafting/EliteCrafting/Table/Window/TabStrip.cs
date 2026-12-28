using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace EliteCrafting.Tables.Window
{
    /// <summary>
    /// The Rune Table's tabs, copied from the crafting panel's own and side by side as the game spaces its Craft and
    /// Upgrade tabs. When the shown ones would run past the panel (four of them), they narrow together to end as far from
    /// its right edge as the first starts from its left, their labels shrinking to fit.
    /// </summary>
    internal sealed class TabStrip
    {
        private const float Spacing = 1.07f;

        private readonly RectTransform _panel;
        private readonly Button[] _tabs;
        private readonly float _left;
        private readonly float _top;
        private readonly Vector2 _size;

        public TabStrip(RectTransform panel, Button template, int count, Action<int> clicked)
        {
            _panel = panel;
            Rect first = Rects.Pin((RectTransform)template.transform);
            _left = first.x;
            _top = first.y;
            _size = first.size;
            _tabs = new Button[count];
            for (int i = 0; i < count; i++)
            {
                Button tab = i == 0 ? template : Object.Instantiate(template, template.transform.parent, false);
                tab.onClick = new Button.ButtonClickedEvent();
                int index = i;
                tab.onClick.AddListener(() => clicked(index));
                _tabs[i] = tab;
            }
        }

        /// <summary>Shows the tabs that <paramref name="shown"/> allows, side by side with no gap; the current one is pressed.</summary>
        public void Show(Func<int, bool> shown, Func<int, string> label, int current)
        {
            int count = 0;
            for (int i = 0; i < _tabs.Length; i++)
            {
                count += shown(i) ? 1 : 0;
            }
            float step = Mathf.Min(_size.x * Spacing, Room() / Mathf.Max(1, count));
            int slot = 0;
            for (int i = 0; i < _tabs.Length; i++)
            {
                _tabs[i].gameObject.SetActive(shown(i));
                _tabs[i].interactable = i != current;
                if (shown(i))
                {
                    Rects.Place((RectTransform)_tabs[i].transform, _left + slot++ * step, _top, step / Spacing, _size.y);
                    Write(_tabs[i], label(i));
                }
            }
        }

        // From the first tab's left edge to as far from the panel's right edge. Measured in the tabs' own parent.
        private float Room()
        {
            var parent = (RectTransform)_tabs[0].transform.parent;
            float panelLeft = parent.InverseTransformPoint(_panel.TransformPoint(_panel.rect.min)).x - parent.rect.xMin;
            float panelRight = parent.InverseTransformPoint(_panel.TransformPoint(_panel.rect.max)).x - parent.rect.xMin;
            float room = panelRight - (_left - panelLeft) - _left;
            return room > _size.x ? room : float.MaxValue;
        }

        private static void Write(Button tab, string text)
        {
            TMP_Text? label = tab.GetComponentInChildren<TMP_Text>(true);
            if (label == null)
            {
                return;
            }
            if (!label.enableAutoSizing)
            {
                label.fontSizeMax = label.fontSize;
                label.fontSizeMin = label.fontSize * 0.6f;
                label.enableAutoSizing = true;
                label.enableWordWrapping = false;
            }
            label.text = text;
        }
    }
}
