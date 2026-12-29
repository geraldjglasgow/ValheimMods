using System.Collections.Generic;
using PatchGuard;
using Translations;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Crossings
{
    /// <summary>
    /// A rope bridge post in the world. Looked at, it finds the post across from it by itself (<see cref="BridgePlan"/>), so
    /// nobody has to walk back round the gorge to pick the other end: it shows the ropes in the air, the length and the cost
    /// or why it cannot be done, and the use key hangs the bridge (<see cref="BridgeHanging"/>). With several posts in reach
    /// Shift and use goes to the next. A post keeps nothing of its own: whether a bridge hangs from it is read from the
    /// bridges. When it is broken or taken down, its owner takes down what hangs from it.
    /// </summary>
    public sealed class BridgePost : MonoBehaviour, Hoverable, Interactable
    {
        private const float PlanEvery = 0.5f;
        private static readonly List<BridgePost> loaded = new List<BridgePost>();

        private ZNetView view;
        private BridgePlan plan;
        private string hover = "";
        private float nextPlan;
        private int open, choice;

        /// <summary>Every post loaded on this game.</summary>
        public static IReadOnlyList<BridgePost> Loaded => loaded;

        private void Awake()
        {
            view = GetComponent<ZNetView>();
            if (view == null || !view.IsValid())
                return;
            loaded.Add(this);
            WearNTear wear = GetComponent<WearNTear>();
            wear.m_onDestroyed += Guard.Wrap("Rope bridge post", Fell);
        }

        private void OnDestroy() => loaded.Remove(this);

        // Broken or taken down (not unloaded): the game calls this on the post's owner.
        private void Fell() => RopeBridge.DropFrom(transform.position);

        /// <summary>The post standing at a place; null for none loaded there.</summary>
        public static BridgePost At(Vector3 place)
        {
            foreach (BridgePost post in loaded)
            {
                if (post != null && post.view.IsValid() && RopeBridge.Same(post.transform.position, place))
                    return post;
            }
            return null;
        }

        public string GetHoverName() => Lang.Get("ebp_crossings_post");

        public float GetHoverOffset() => 0f;

        public string GetHoverText()
        {
            if (view == null || !view.IsValid())
                return "";
            if (Time.time >= nextPlan)
                Plan();
            if (plan != null && plan.Why == null)
                BridgeLine.Show(plan);
            return hover;
        }

        private void Plan()
        {
            nextPlan = Time.time + PlanEvery;
            List<BridgePlan> plans = BridgePlan.For(this);
            open = plans.FindIndex(p => p.Why != null);
            open = open < 0 ? plans.Count : open;
            plan = open > 0 ? plans[choice % open] : plans.Count > 0 ? plans[0] : null;
            hover = Localization.instance.Localize(Text());
        }

        private string Text()
        {
            string name = GetHoverName();
            if (plan == null)
                return name + "\n" + Lang.Format("ebp_crossings_alone", BridgePlan.Shortest, BridgePlan.Longest);
            if (plan.Why != null)
                return name + "\n" + plan.Why;
            string text = name + "\n" + Key("$KEY_Use") + Lang.Format("ebp_crossings_hang", Mathf.RoundToInt(plan.Spec.Length))
                + "\n" + BridgeCost.Text(BridgeCost.Of(plan.Spec.Length));
            if (open < 2)
                return text;
            bool pad = ZInput.IsNonClassicFunctionality() && ZInput.IsGamepadActive();
            return text + "\n" + Key((pad ? "$KEY_AltKeys" : "$KEY_AltPlace") + " + $KEY_Use") + Lang.Format("ebp_crossings_next", choice % open + 1, open);
        }

        private static string Key(string key) => "[<color=yellow><b>" + key + "</b></color>] ";

        public bool Interact(Humanoid user, bool hold, bool alt)
        {
            if (hold || !(user is Player player) || view == null || !view.IsValid())
                return false;
            if (alt)
                choice++;
            Plan();
            if (alt)
                return false;
            if (plan != null && plan.Why == null)
            {
                nextPlan = 0f;
                return Guard.Run("Rope bridge", BridgeHanging.Hang, player, plan);
            }
            player.Message(MessageHud.MessageType.Center, plan?.Why ?? Lang.Format("ebp_crossings_alone", BridgePlan.Shortest, BridgePlan.Longest));
            return false;
        }

        public bool UseItem(Humanoid user, ItemDrop.ItemData item) => false;
    }
}
