using System;
using System.Collections.Generic;
using Translations;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Town
{
    /// <summary>
    /// A lift: sent up and down with the use key on its platform, on the bed it leaves below or on its head above
    /// (<see cref="LiftHead"/>, which decides how high it goes). The ZDO's owner decides every run (<see cref="LiftRun"/>) and
    /// <see cref="LiftCar"/> shows it on every peer. It crushes nobody: on the way down the owner looks underneath and holds
    /// it still until the place is free, and it does not set off into something built in the shaft or with a cart sticking out.
    /// </summary>
    public sealed class Lift : MonoBehaviour, Hoverable, Interactable
    {
        private const string PullCall = "EBP_LiftPull";

        // A moment between the pull and the start: every peer knows of it by then, and riders stand clear of the edge.
        private const float Every = 0.2f, Delay = 0.7f, FreeFor = 1f;

        private static readonly List<Lift> standing = new List<Lift>();

        /// <summary>Half the platform's width; set on the prefab.</summary>
        public float m_half = LiftShape.Small;

        private ZNetView view;
        private uint seen = uint.MaxValue;
        private float free;
        private string title;

        /// <summary>The lifts in the loaded part of the world.</summary>
        public static IReadOnlyList<Lift> Standing => standing;

        public LiftCar Car { get; private set; }

        /// <summary>Makes a prefab a lift of this size.</summary>
        public static Action<GameObject> Fit(float half) => piece =>
        {
            piece.AddComponent<LiftCar>();
            piece.AddComponent<Lift>().m_half = half;
        };

        private void Awake()
        {
            view = GetComponent<ZNetView>();
            Car = GetComponent<LiftCar>();
            // Not the ghost in a builder's hands: it has no ZDO.
            if (view == null || !view.IsValid())
                return;
            standing.Add(this);
            title = GetComponent<Piece>().m_name;
            view.Register<bool>(PullCall, RPC_Pull);
        }

        private void Start()
        {
            if (!standing.Contains(this))
                return;
            Look();
            InvokeRepeating(nameof(Look), Every * UnityEngine.Random.value, Every);
        }

        private void OnDestroy() => standing.Remove(this);

        private void Look()
        {
            if (!view.IsValid())
                return;
            if (seen != view.GetZDO().DataRevision)
            {
                seen = view.GetZDO().DataRevision;
                Car.Follow(LiftRun.Read(view.GetZDO()));
            }
            Car.Rig(LiftHead.Over(this, out _));
            if (view.IsOwner())
                Mind();
        }

        // On its owner, while it goes down: held still over whatever is underneath, and sent on once that has been gone a while.
        private void Mind()
        {
            LiftRun run = Car.Run;
            if (run.Up || Car.Height <= 0f)
                return;
            bool clear = !LiftSpace.Under(this, Car.Height);
            free = clear ? free + Every : 0f;
            if (run.Waits && free >= FreeFor)
                Send(Car.Height, 0f, 0f, false);
            else if (!run.Waits && !clear)
                Send(Car.Height, Car.Height, 0f, false);
        }

        private void Send(float from, float to, float delay, bool up)
        {
            new LiftRun(from, to, ZNet.instance.GetTimeSeconds() + delay, up).Write(view.GetZDO());
            seen = view.GetZDO().DataRevision;
            Car.Follow(LiftRun.Read(view.GetZDO()));
        }

        /// <summary>The use key, here or on the head: to the other stop.</summary>
        public bool Pull(Humanoid user)
        {
            if (!view.IsValid() || !PrivateArea.CheckAccess(transform.position))
                return true;
            bool up = !Car.Run.Up;
            string no = Refusal(up);
            if (no != null)
                user.Message(MessageHud.MessageType.Center, Lang.Get(no));
            else
                view.InvokeRPC(PullCall, up);
            return no == null;
        }

        /// <summary>Its head is gone: down it comes.</summary>
        public void Lower()
        {
            if (view.IsValid() && Car.Run.Up)
                view.InvokeRPC(PullCall, false);
        }

        // Two players who pull at once ask for the same stop, so the second changes nothing.
        private void RPC_Pull(long sender, bool up)
        {
            if (!view.IsOwner() || Car.Run.Up == up || Refusal(up) != null)
                return;
            LiftHead.Over(this, out float top);
            Send(Car.Height, up ? top : 0f, Car.Settled ? Delay : 0f, up);
        }

        // Why it cannot go now, as a word's key; null when it can.
        private string Refusal(bool up)
        {
            if (LiftHead.Over(this, out float top) == null && up)
                return "ebp_town_lift_nohead";
            if (LiftSpace.CartOver(this, Car.Height))
                return "ebp_town_lift_cart";
            bool built = up ? LiftSpace.Built(this, Car.Height + 0.35f, top + 0.05f) : LiftSpace.Built(this, 0.15f, Car.Height - 0.15f);
            return built ? "ebp_town_lift_blocked" : null;
        }

        public string GetHoverName() => title;

        public float GetHoverOffset() => 0f;

        public string GetHoverText()
        {
            if (!view.IsValid())
                return "";
            string name = GetHoverName();
            if (!PrivateArea.CheckAccess(transform.position, 0f, false))
                return Localization.instance.Localize(name + "\n$piece_noaccess");
            if (!Car.Run.Up && !Car.Run.Waits && LiftHead.Over(this, out _) == null)
                return Localization.instance.Localize(name) + "\n" + Lang.Get("ebp_town_lift_nohead");
            return Localization.instance.Localize(name + Hint());
        }

        /// <summary>What the use key does now, and why the platform holds still when it does.</summary>
        public string Hint() => (Car.Run.Waits ? "\n" + Lang.Get("ebp_town_lift_waits") : "")
            + "\n[<color=yellow><b>$KEY_Use</b></color>] " + Lang.Get(Car.Run.Up ? "ebp_town_lift_lower" : "ebp_town_lift_raise");

        public bool Interact(Humanoid user, bool hold, bool alt) => !hold && Pull(user);

        public bool UseItem(Humanoid user, ItemDrop.ItemData item) => false;
    }
}
