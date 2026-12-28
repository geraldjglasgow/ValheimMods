using System;
using System.Collections.Generic;
using System.Text;
using EliteCrafting.Text;
using TMPro;
using UnityEngine;

namespace EliteCrafting.Tables.Window
{
    /// <summary>
    /// The pills under a tab's text (user request 2026-10-07: "the mod name in a pill like thing colored with respect to
    /// the essence theme/color. you can hover the pill to see info about it"): one rounded tag per inscription, laid left
    /// to right in rows at the bottom of the text area. Shown small to read (what an essence can give), in two rows at most,
    /// what does not fit being one "+N more" pill whose hover lists the rest; or larger to click (an item's own inscriptions,
    /// one of them picked), in as many rows as they need, so every one can be reached. Hidden on other tabs and with
    /// nothing to show (<see cref="Hide"/>).
    /// </summary>
    internal sealed class PillStrip
    {
        private const int SmallRows = 2;
        private const int PickRows = 5;   // an item holds four inscriptions at most, a row each at worst
        // Small tags (user 2026-10-07: "The pill abilities need to be way smaller"); the ones to click are bigger targets.
        private const float SmallHeight = 15f;
        private const float SmallFont = 10.5f;
        private const float PickHeight = 21f;
        private const float PickFont = 13f;
        private const float Gap = 3f;
        private const float Pad = 5f;

        private readonly RectTransform _root;
        private readonly TMP_Text _font;
        private readonly List<PillView> _views = new List<PillView>();
        private float _width;
        private float _height = SmallHeight;
        private float _fontSize = SmallFont;
        private int _rows = SmallRows;
        private Action<string>? _pick;

        public PillStrip(RectTransform parent, TMP_Text font)
        {
            var go = new GameObject("ECF_Pills", typeof(RectTransform));
            go.layer = parent.gameObject.layer;
            _root = (RectTransform)go.transform;
            _root.SetParent(parent, false);
            _font = font;
            go.SetActive(false);
        }

        /// <summary>Sizes the strip for these pills and says how high it is: two rows to read, the rows they need to pick from.</summary>
        public float Measure(IReadOnlyList<Pill> pills, float width, bool pickable)
        {
            _height = pickable ? PickHeight : SmallHeight;
            _fontSize = pickable ? PickFont : SmallFont;
            _width = width;
            _rows = pickable ? PickRows : SmallRows;
            var at = new Vector2(0f, 0f);
            for (int i = 0; pickable && i < pills.Count && Fits(ref at, Width(pills[i].Name)); i++)
            {
                at.x += Width(pills[i].Name) + Gap;
            }
            return pickable ? at.y + _height : SmallRows * (_height + Gap) - Gap;
        }

        public void Place(float x, float y, float height) => Rects.Place(_root, x, y, _width, height);

        public void Hide()
        {
            if (_root.gameObject.activeSelf)
            {
                _root.gameObject.SetActive(false);
            }
        }

        /// <summary>Shows the pills in the tone; with <paramref name="pick"/> a click on an open one hands its id over.</summary>
        public void Show(IReadOnlyList<Pill> pills, Color tone, Action<string>? pick)
        {
            _pick = pick;
            _root.gameObject.SetActive(pills.Count > 0);
            int used = Lay(pills, tone);
            for (int i = used; i < _views.Count; i++)
            {
                _views[i].Root.SetActive(false);
            }
        }

        // Greedy rows; when a pill does not fit on the last row, a "+N more" pill takes the rest (one pill earlier when
        // it does not fit itself). Returns how many views are in use.
        private int Lay(IReadOnlyList<Pill> pills, Color tone)
        {
            var at = new Vector2(0f, 0f);
            for (int i = 0; i < pills.Count; i++)
            {
                float width = Width(pills[i].Name);
                if (!Fits(ref at, width))
                {
                    return More(pills, i, tone, at);
                }
                Put(i, pills[i], tone, at, width);
                at.x += width + Gap;
            }
            return pills.Count;
        }

        private int More(IReadOnlyList<Pill> pills, int first, Color tone, Vector2 at)
        {
            string label = Words.Localize("$ecf_table_pill_more", (pills.Count - first).ToString());
            float width = Width(label);
            if (at.x + width > _width && first > 0)
            {
                first--;
                at = View(first).At;
                label = Words.Localize("$ecf_table_pill_more", (pills.Count - first).ToString());
                width = Width(label);
            }
            Put(first, new Pill(label, Rest(pills, first)), tone, at, width);
            return first + 1;
        }

        private void Put(int index, Pill pill, Color tone, Vector2 at, float width)
        {
            Action<string>? pick = _pick;
            Action? click = pick != null && pill.Id.Length > 0 && !pill.Closed ? () => pick(pill.Id) : (Action?)null;
            View(index).Show(pill, tone, at, new Vector2(width, _height), _fontSize, pick != null, click);
        }

        // Moves to the next row when the pill does not fit on this one; false past the last row.
        private bool Fits(ref Vector2 at, float width)
        {
            if (at.x + width <= _width || at.x == 0f)
            {
                return true;
            }
            if (at.y + _height + Gap > (_rows - 1) * (_height + Gap) + 0.5f)
            {
                return false;
            }
            at = new Vector2(0f, at.y + _height + Gap);
            return true;
        }

        private static string Rest(IReadOnlyList<Pill> pills, int first)
        {
            var sb = new StringBuilder();
            for (int i = first; i < pills.Count; i++)
            {
                sb.Append(i > first ? "\n" : "").Append(pills[i].Name);
            }
            return sb.ToString();
        }

        private float Width(string label) => Mathf.Min(_width, _font.GetPreferredValues(label, 1000f, _height).x
            * _fontSize / Mathf.Max(1f, _font.fontSize) + 2f * Pad);

        private PillView View(int index)
        {
            while (_views.Count <= index)
            {
                _views.Add(new PillView(_root, _font));
            }
            return _views[index];
        }
    }
}
