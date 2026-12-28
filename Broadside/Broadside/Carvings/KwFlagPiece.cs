using System.Collections.Generic;
using PatchGuard;
using UnityEngine;

namespace Broadside
{
    /// <summary>
    /// A flag in the world (<see cref="KwFlags"/>), on every peer: its cloth from its ZDO (<see cref="KwFlagSpec"/>), read once a
    /// second and dressed again when it changes, and on a screen flown in the wind over it (<see cref="KwFlagCloth"/>: the
    /// game's wind, less the speed of the ship it rides): every frame within <see cref="Near"/>, fifteen times a second beyond,
    /// not past <see cref="Range"/> or out of view. E opens its window: size, the field's dye and the pattern as a sail's
    /// (<see cref="KwPatternField"/>), shown on this screen as they are picked; OK writes them the sign's way (the player's game
    /// claims the flag, where the ward lets him) and gives the server his own picture if he put one on
    /// (<see cref="KwPictures.Share(string)"/>). Nothing is sent for its motion; a dedicated server only keeps its ZDO.
    /// </summary>
    public sealed class KwFlagPiece : MonoBehaviour, Hoverable, Interactable, IKwFitted
    {
        private const float Near = 35f, Range = 90f, Far = 1f / 15f;
        private const string SizeKey = "size", FieldKey = "field";
        private readonly Vector3[] points = new Vector3[KwFlagCloth.Count];
        private ZNetView? view;
        private Transform? cloth;
        private Mesh? sheet;
        private Renderer? look;
        private KwShipWind? ship;
        private KwFlagKind kind = KwFlagKind.All[0];
        private KwFlagSpec spec = KwFlagSpec.Standard, picked = KwFlagSpec.Standard;
        private string shown = "";
        private float wait;
        private bool open, broken;

        private ZDO? Zdo => view != null && view.IsValid() ? view.GetZDO() : null;

        private void Start()
        {
            (view, kind) = (GetComponent<ZNetView>(), KwFlagKind.Of(Utils.GetPrefabName(gameObject)));
            if (Zdo == null)
            {
                enabled = false;
                return;
            }
            cloth = KwShipBody.Drawn ? transform.Find(KwFlags.Cloth) : null;
            enabled = cloth != null;
            if (cloth == null)
                return;
            cloth.GetComponent<MeshFilter>().sharedMesh = sheet = KwFlagCloth.Sheet(name);
            look = cloth.GetComponent<Renderer>();
            InvokeRepeating(nameof(Refresh), 0f, 1f);
        }

        public void Fitted() => Refresh();

        private void Refresh() => Guard.Run("Broadside flag", () =>
        {
            ship = GetComponentInParent<KwShipWind>();
            if (!open && Zdo is ZDO zdo)
                Show(KwFlagSpec.Read(zdo.GetString(KwFlagSpec.Hash)));
        });

        // The cloth dressed; its size is in its points.
        private void Show(KwFlagSpec now)
        {
            string key = now.ToString();
            if (key == shown || look == null)
                return;
            (shown, spec, wait) = (key, now, 0f);
            if (KwFlagLooks.Of(now, kind.Wide, kind.High) is Material dyed)
                look.sharedMaterial = dyed;
        }

        // A throw is reported once and stops this flag, rather than once a frame.
        private void Update()
        {
            wait -= Time.deltaTime;
            if (wait > 0f || broken || sheet == null)
                return;
            Camera? eye = Utils.GetMainCamera();
            float far = eye != null ? (eye.transform.position - transform.position).sqrMagnitude : float.MaxValue;
            wait = far > Near * Near ? Far : 0f;
            if (far > Range * Range || look != null && !look.isVisible && sheet.bounds.size.sqrMagnitude > 0f)
                return;
            broken = true;
            Guard.Run("Broadside flag", static f => f.Draw(), this);
            broken = false;
        }

        private void Draw()
        {
            (Vector3 wind, float strength) = Air();
            float now = ZNet.instance != null ? (float)(ZNet.instance.GetTimeSeconds() % 3600.0) : Time.time;
            Vector3 blows = cloth!.InverseTransformDirection(wind), up = cloth.InverseTransformDirection(Vector3.up);
            if (kind.Flies)
                KwFlagCloth.Fly(points, kind.Wide * spec.Size, kind.High * spec.Size, blows, up, strength, now);
            else
                KwFlagCloth.Hang(points, kind.Wide * spec.Size, kind.High * spec.Size, blows, up, strength, now);
            KwFlagCloth.Put(sheet!, points);
        }

        // The wind over the flag (level) and how hard it blows for it, 0 to 1, as the pennant takes it.
        private (Vector3 Wind, float Strength) Air()
        {
            EnvMan? env = EnvMan.instance;
            if (env == null)
                return (Vector3.back, 0.3f);
            float intensity = Mathf.Clamp01(env.GetWindIntensity()), speed = KwApparentWind.Strongest * Mathf.Sqrt(Mathf.Lerp(0.25f, 1f, intensity));
            Vector3 to = env.GetWindDir(), moving = ship != null ? ship.Velocity : Vector3.zero;
            Vector3 wind = new Vector3(to.x, 0f, to.z).normalized * speed - new Vector3(moving.x, 0f, moving.z);
            return (wind, Mathf.Clamp01(intensity * Mathf.Min(1.5f, wind.magnitude / speed)));
        }

        public bool Interact(Humanoid user, bool hold, bool alt) => !hold && user == Player.m_localPlayer && Guard.Run("Broadside flag window", Open);

        private bool Open()
        {
            if (!(Zdo is ZDO zdo) || !PrivateArea.CheckAccess(transform.position))
                return false;
            picked = KwFlagSpec.Read(zdo.GetString(KwFlagSpec.Hash));
            open = true;
            KwForm.Open(kind.Label, Fields(picked), Changed, form => Done(form != null), noted: true);
            return true;
        }

        private static List<KwField> Fields(KwFlagSpec spec)
        {
            List<string> dyes = new List<string> { "Undyed" };
            dyes.AddRange(KwSailDye.Labels);
            List<KwField> fields = new List<KwField>
            {
                KwField.Number(SizeKey, "Size", spec.Size, KwFlagSpec.Least, KwFlagSpec.Most, 0.05f, "x"),
                KwField.Choice(FieldKey, "Cloth", dyes.ToArray(), spec.Field + 1),
            };
            fields.AddRange(KwPatternField.Fields(spec.Pattern, "Pattern"));
            return fields;
        }

        // What the window holds now, shown on the flag; another pattern builds the window again with its own rows.
        private void Changed(KwFormValues form)
        {
            int was = picked.Pattern.Kind;
            picked = new KwFlagSpec(form.Number(SizeKey), form.ChoiceIndex(FieldKey) - 1, KwPatternField.Read(form, picked.Pattern));
            if (this != null)
                Show(picked);
            // kept before the window is built again, which reports back here at once
            if (picked.Pattern.Kind != was)
                KwForm.Refill(kind.Label, Fields(picked));
            KwForm.Say(KwPatternField.Note(picked.Pattern));
        }

        private void Done(bool ok)
        {
            open = false;
            if (this == null)
                return;
            if (ok && Zdo is ZDO zdo && PrivateArea.CheckAccess(transform.position))
            {
                view!.ClaimOwnership();
                zdo.Set(KwFlagSpec.Hash, picked.ToString());
                KwPictures.Share(picked.ToString());
            }
            Refresh();
        }

        public bool UseItem(Humanoid user, ItemDrop.ItemData item) => false;

        public string GetHoverText() => Localization.instance.Localize(kind.Label + "\n[<color=yellow><b>$KEY_Use</b></color>] Size, cloth and picture");

        public string GetHoverName() => kind.Label;

        public float GetHoverOffset() => 0f;

        private void OnDestroy()
        {
            if (sheet != null)
                Destroy(sheet);
        }
    }
}
