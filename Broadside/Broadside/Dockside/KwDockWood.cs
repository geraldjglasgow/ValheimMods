using PatchGuard;
using UnityEngine;

namespace Broadside
{
    /// <summary>
    /// The wood a placed decoration is made of (<see cref="KwDockWoods"/>), on every decoration that has any, the
    /// hammock and the net winch: read from its ZDO
    /// (<see cref="Key"/>, a dock material's id; none, as in every world from before, is plain wood) as it wakes on every
    /// peer, a dedicated server too, before the game or the level of detail reads its parts. From it each peer sets the same:
    /// its requirements, so what it gives back is what it cost; its name; its health and what weather and fire do to it
    /// (<see cref="KwDockSturdy"/>); a beacon's fuel lasting longer and a lantern pole's light reaching farther the later the
    /// wood; and, where there is a screen, its look (<see cref="KwDockWoodLook"/>). The placing game writes the key in the frame
    /// it places the piece (<see cref="Take"/>), so it travels with the new piece. Nothing else is sent.
    /// </summary>
    public sealed class KwDockWood : MonoBehaviour, IKwFitted
    {
        /// <summary>The ZDO string a decoration keeps its wood in.</summary>
        public const string Key = "bs_dock_wood";

        private const float Longer = 0.25f;
        private static readonly int Hash = Key.GetStableHashCode();
        private ZNetView? view;
        private Fireplace? fire;
        private float whole = -1f, burns;

        public KwPierKind Kind { get; private set; } = KwPierKinds.Wood;

        /// <summary>Put on a decoration's prefab when it may be made in any of the woods.</summary>
        public static void Fit(GameObject piece, KwDockDef? def)
        {
            if (KwDockWoods.Has(def))
                piece.AddComponent<KwDockWood>();
        }

        /// <summary>A piece that has made its parts anew (a hammock hung) put in its wood again.</summary>
        public void Again()
        {
            if (Kind != KwPierKinds.Wood && KwIcons.CanRender)
                KwDockWoodLook.Dress(transform, Kind);
        }

        // A placed piece only: a ghost and a preview have no network data, and are dressed by who shows them.
        private void Awake()
        {
            view = GetComponent<ZNetView>();
            if (view != null && view.IsValid())
                Guard.Run("Broadside decoration's wood", Read);
        }

        private void Read() => Wear(KwPierKinds.Of(view!.GetZDO().GetString(Hash)));

        /// <summary>A fit-out has just written its values to this piece: its wood among them.</summary>
        public void Fitted()
        {
            if (view != null && view.IsValid())
                Read();
        }

        /// <summary>A decoration just placed on this game made in a wood: kept in its new ZDO and put on at once.</summary>
        public static void Take(GameObject? piece, KwPierKind kind)
        {
            KwDockWood? made = piece != null ? piece.GetComponent<KwDockWood>() : null;
            if (made == null || made.view == null || !made.view.IsValid() || made.Kind == kind)
                return;
            made.view.GetZDO().Set(Hash, kind.Id);
            made.Wear(kind);
        }

        private void Wear(KwPierKind kind)
        {
            Kind = kind;
            KwDockDef? def = KwDockWoods.Def(Utils.GetPrefabName(gameObject));
            if (def == null)
                return;
            Piece piece = GetComponent<Piece>();
            (piece.m_resources, piece.m_name) = (KwDockWoods.Requirements(def, kind), KwDockWoods.Name(def, kind));
            Strengthen(kind);
            Light(kind);
            if (KwIcons.CanRender)
                KwDockWoodLook.Dress(transform, kind);
        }

        // From the health the game woke it with, however often it is put in a wood.
        private void Strengthen(KwPierKind kind)
        {
            WearNTear? wear = GetComponent<WearNTear>();
            if (wear == null)
                return;
            whole = whole < 0f ? wear.m_health : whole;
            wear.m_health = whole;
            KwDockSturdy.Make(wear, kind);
        }

        // The beacon's fuel lasts a quarter longer for each wood past the first three; a lantern burns brighter.
        private void Light(KwPierKind kind)
        {
            int stage = KwDockSturdy.Stage(kind);
            if (TryGetComponent(out KwDockLantern lantern))
                lantern.Stage = stage;
            if (fire == null && TryGetComponent(out fire))
                burns = fire!.m_secPerFuel;
            if (fire != null)
                fire.m_secPerFuel = burns * (1f + Longer * stage);
        }
    }
}
