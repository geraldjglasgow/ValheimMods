using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace EliteCrafting.Tables.Window
{
    /// <summary>
    /// One pill of a <see cref="PillStrip"/>: the rounded tag (<see cref="PillArt"/>, sliced) tinted in the strip's colour,
    /// its name in a copy of the description's font, a <see cref="TipHover"/> for its hover box and a
    /// <see cref="PillClick"/> on a strip to pick from, where the picked one is bright, the others darker and one that
    /// cannot be picked faded.
    /// </summary>
    internal sealed class PillView
    {
        private const float UnpickedShade = 0.55f;
        private const float ClosedAlpha = 0.45f;

        private readonly Image _back;
        private readonly TMP_Text _label;
        private readonly TipHover _tip;
        private readonly PillClick _click;

        public PillView(RectTransform parent, TMP_Text font)
        {
            Root = new GameObject("pill", typeof(RectTransform), typeof(Image));
            Root.layer = parent.gameObject.layer;
            Root.transform.SetParent(parent, false);
            _back = Root.GetComponent<Image>();
            _back.sprite = PillArt.Sprite;
            _back.type = Image.Type.Sliced;
            _back.raycastTarget = true;
            _tip = Root.AddComponent<TipHover>();
            _click = Root.AddComponent<PillClick>();
            _label = Object.Instantiate(font, Root.transform, false);
            _label.name = "label";
            var rect = _label.rectTransform;
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = rect.offsetMax = Vector2.zero;
            _label.enableAutoSizing = false;
            _label.alignment = TextAlignmentOptions.Center;
            _label.overflowMode = TextOverflowModes.Ellipsis;
            _label.enableWordWrapping = false;
            _label.raycastTarget = false;
        }

        public GameObject Root { get; }

        /// <summary>Where the pill sits in its strip, from the top left (x right, y down).</summary>
        public Vector2 At { get; private set; }

        public void Show(Pill pill, Color tone, Vector2 at, Vector2 size, float fontSize, bool pickable, Action? click)
        {
            Root.SetActive(true);
            At = at;
            Rects.Place((RectTransform)Root.transform, at.x, at.y, size.x, size.y);
            _back.pixelsPerUnitMultiplier = EndScale(_back, size.y);
            Paint(pill, tone, pickable);
            _label.text = pill.Name;
            _label.fontSize = fontSize;
            _tip.Set(pill.Name, pill.Text);
            _click.Clicked = click;
        }

        private void Paint(Pill pill, Color tone, bool pickable)
        {
            Color back = pickable && !pill.Chosen ? Color.Lerp(Color.black, tone, UnpickedShade) : tone;
            Color label = Color.Lerp(tone, Color.white, 0.75f);
            back.a = label.a = pill.Closed ? ClosedAlpha : 1f;
            _back.color = back;
            _label.color = label;
        }

        // A sliced border's width in UI units is its pixels / (sprite pixels per unit / canvas reference pixels per unit
        // * multiplier). This multiplier makes the round ends exactly half the pill's height wide, so its ends are half
        // circles (without it the borders came out hundreds of units wide and were squeezed into one ellipse: "these
        // look like ovals", 2026-10-07).
        private static float EndScale(Image image, float height)
        {
            float reference = image.canvas != null ? image.canvas.referencePixelsPerUnit : 100f;
            return PillArt.TextureHeight / height * reference / PillArt.PixelsPerUnit;
        }
    }

    /// <summary>A left click on a pill to pick it; nothing on a pill that only shows.</summary>
    internal sealed class PillClick : MonoBehaviour, IPointerClickHandler
    {
        public Action? Clicked { get; set; }

        public void OnPointerClick(PointerEventData eventData)
        {
            if (eventData.button == PointerEventData.InputButton.Left)
            {
                Clicked?.Invoke();
            }
        }
    }
}
