using System.Collections.Generic;
using EliteBuildingPieces.Sets.Crossings;
using PatchGuard;
using Translations;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Grounds
{
    /// <summary>
    /// A post a line hangs from (<see cref="FerryPost"/>, <see cref="ZipPost"/>), linked the way the rope bridge's posts are:
    /// looked at, it finds the post across by itself, shows the rope in the air, the length and the cost or why it cannot be
    /// done, and the use key hangs it; Shift and use goes to the next post. Once a line leaves it, the use key uses that
    /// line. A post keeps nothing of its own; when it is broken or taken down, what hangs from it comes down with it.
    /// </summary>
    public abstract class LinePost : MonoBehaviour, Hoverable, Interactable
    {
        private const float PlanEvery = 0.5f;
        private static readonly List<LinePost> loaded = new List<LinePost>();
        private static readonly List<LinePlan> plans = new List<LinePlan>();

        private ZNetView view;
        private LinePlan plan;
        private string hover = "";
        private float nextPlan;
        private int open, choice;

        /// <summary>The key of its name, and what it says when no other post is in reach.</summary>
        protected abstract string Word { get; }
        protected abstract string Alone { get; }

        /// <summary>The line to another post of its kind; null when that is not meant for this one at all.</summary>
        protected abstract LinePlan PlanTo(LinePost other);

        private bool Here => view != null && view.IsValid();

        protected void Awake()
        {
            view = GetComponent<ZNetView>();
            if (!Here)
                return;
            loaded.Add(this);
            GetComponent<WearNTear>().m_onDestroyed += Guard.Wrap("Line post", Fell);
        }

        protected void OnDestroy() => loaded.Remove(this);

        // Broken or taken down (not unloaded): the game calls this on the post's owner.
        private void Fell() => HungLine.DropFrom(transform.position);

        /// <summary>Whether a post stands at a place.</summary>
        public static bool At(Vector3 place)
        {
            foreach (LinePost post in loaded)
            {
                if (post != null && post.Here && RopeBridge.Same(post.transform.position, place))
                    return true;
            }
            return false;
        }

        public string GetHoverName() => Lang.Get(Word);

        public float GetHoverOffset() => 0f;

        public string GetHoverText()
        {
            if (!Here)
                return "";
            if (Time.time >= nextPlan)
                Look();
            if (plan != null && plan.Why == null)
                LineShow.Show(plan);
            return hover;
        }

        private void Look()
        {
            nextPlan = Time.time + PlanEvery;
            HungLine line = HungLine.From(transform.position);
            plan = null;
            if (line == null)
                Plan();
            hover = Localization.instance.Localize(GetHoverName() + "\n" + (line != null ? line.PostText(transform.position) : Text()));
        }

        // The lines that could hang from here: those that can first, the shortest of each before the others.
        private void Plan()
        {
            plans.Clear();
            foreach (LinePost other in loaded)
            {
                LinePlan one = other != null && other != this && other.Here && other.GetType() == GetType() ? PlanTo(other) : null;
                if (one != null)
                    plans.Add(one);
            }
            plans.Sort((a, b) => Rank(a).CompareTo(Rank(b)));
            open = plans.FindIndex(p => p.Why != null);
            open = open < 0 ? plans.Count : open;
            plan = open > 0 ? plans[choice % open] : plans.Count > 0 ? plans[0] : null;
            plans.Clear();
        }

        private static float Rank(LinePlan plan) => plan.Length + (plan.Why != null ? 10000f : 0f);

        private string Text()
        {
            if (plan == null)
                return Alone;
            if (plan.Why != null)
                return plan.Why;
            string text = Key("$KEY_Use") + Lang.Format(Word + "_hang", Mathf.RoundToInt(plan.Length)) + "\n" + BridgeCost.Text(plan.Requirements());
            if (open < 2)
                return text;
            bool pad = ZInput.IsNonClassicFunctionality() && ZInput.IsGamepadActive();
            return text + "\n" + Key((pad ? "$KEY_AltKeys" : "$KEY_AltPlace") + " + $KEY_Use") + Lang.Format("ebp_grounds_line_next", choice % open + 1, open);
        }

        public static string Key(string key) => "[<color=yellow><b>" + key + "</b></color>] ";

        public bool Interact(Humanoid user, bool hold, bool alt)
        {
            if (hold || !(user is Player player) || !Here)
                return false;
            HungLine line = HungLine.From(transform.position);
            if (line != null)
                return line.UseFrom(transform.position, player);
            if (alt)
                choice++;
            Look();
            if (alt)
                return false;
            if (plan != null && plan.Why == null)
            {
                nextPlan = 0f;
                return Guard.Run("Hung line", LineHanging.Hang, player, plan);
            }
            player.Message(MessageHud.MessageType.Center, plan?.Why ?? Alone);
            return false;
        }

        public bool UseItem(Humanoid user, ItemDrop.ItemData item) => false;
    }
}
