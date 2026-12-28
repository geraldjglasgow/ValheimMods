using System.Collections.Generic;
using PatchGuard;
using UnityEngine;

namespace Broadside
{
    /// <summary>
    /// A stern carving on the dock (<see cref="KwCarvings"/>), on every peer: its size, wood and paint from its ZDO, read once
    /// a second and drawn when they change. E opens a small window (<see cref="KwForm"/>) on the three; the board shows them on
    /// this screen as they are picked, and OK writes them the name board's way: the picking player's game claims the board and
    /// sets its ZDO, where the ward lets him. A placement ghost shows the board as carved.
    /// </summary>
    public sealed class KwCarvingPiece : MonoBehaviour, Hoverable, Interactable
    {
        private const string SizeKey = "size", PaintKey = "paint";
        private ZNetView? view;
        private Transform? model;
        private string shown = "", label = "Carving";
        private bool open;

        private ZDO? Zdo => view != null && view.IsValid() ? view.GetZDO() : null;

        private void Start()
        {
            (view, model) = (GetComponent<ZNetView>(), transform.Find("model"));
            if (Zdo == null)
                return;
            label = GetComponent<Piece>().m_name;
            InvokeRepeating(nameof(Refresh), 0f, 1f);
        }

        private void Refresh() => Guard.Run("Broadside carving", () =>
        {
            if (!open && Zdo is ZDO zdo)
                Show(KwCarvingSpec.Read(zdo.GetString(KwCarvingSpec.Hash)), KwBiomeTiers.Of(zdo));
        });

        // The board at its size (its boxes with it, on a dedicated server too), in its wood and paint.
        private void Show(KwCarvingSpec spec, KwBiomeTier tier)
        {
            string now = spec + "|" + tier.Id;
            if (now == shown || model == null)
                return;
            shown = now;
            model.localScale = Vector3.one * spec.Size;
            if (KwShipBody.Drawn && model.TryGetComponent(out MeshRenderer renderer) && KwCarvings.Look(spec, tier) is Material look)
                renderer.sharedMaterial = look;
        }

        public bool Interact(Humanoid user, bool hold, bool alt) =>
            !hold && user == Player.m_localPlayer && Guard.Run("Broadside carving window", Open);

        private bool Open()
        {
            if (!(Zdo is ZDO zdo) || !PrivateArea.CheckAccess(transform.position))
                return false;
            KwCarvingSpec spec = KwCarvingSpec.Read(zdo.GetString(KwCarvingSpec.Hash));
            List<KwField> fields = new List<KwField>
            {
                KwBiomeField.Field(KwPart.Keel, KwBiomeTiers.Of(zdo)),
                KwField.Number(SizeKey, "Size", spec.Size, KwCarvingSpec.Least, KwCarvingSpec.Most, 0.05f, "x"),
                KwPaintField.Row(PaintKey, "Paint", spec.Paint),
            };
            KwForm.Open(label, fields, form => Changed(form), Done);
            return open = KwForm.IsOpen;
        }

        private void Changed(KwFormValues form)
        {
            if (this != null)
                Show(Picked(form), KwBiomeField.Shown(form));
        }

        private void Done(KwFormValues? form)
        {
            open = false;
            if (this == null)
                return;
            if (form != null && Zdo is ZDO zdo && PrivateArea.CheckAccess(transform.position))
            {
                view!.ClaimOwnership();
                zdo.Set(KwCarvingSpec.Hash, Picked(form).ToString());
                zdo.Set(KwBiomeTiers.Key, KwBiomeField.Shown(form).Id);
            }
            Refresh();
        }

        private static KwCarvingSpec Picked(KwFormValues form) => new KwCarvingSpec(form.Number(SizeKey), KwPaintField.Picked(form, PaintKey));

        public bool UseItem(Humanoid user, ItemDrop.ItemData item) => false;

        public string GetHoverText() => Localization.instance.Localize(label + "\n[<color=yellow><b>$KEY_Use</b></color>] Size, wood and paint");

        public string GetHoverName() => label;

        public float GetHoverOffset() => 0f;
    }
}
