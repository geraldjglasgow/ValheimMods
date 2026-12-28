using BundlePrefabs;
using EliteEquipment.Casters;
using UnityEngine;

namespace EliteEquipment.Weapons.Ranged
{
    /// <summary>
    /// Throwing knives in one player's hand, on every machine that draws them: the throws' clip kept in the player's cast slot
    /// while they are held, a throw heard over the network (<see cref="KnifeAttack"/>) faded in on the upper body at its place
    /// in the clip and out at its end, the chest turned to the aim, and the knife seen only while it is there: gone from the
    /// hand as it flies, back as the hand comes off the belt with the next, three of them fanned before a fan is thrown.
    /// </summary>
    public sealed class KnifeHold : IRangedHold
    {
        private const string Layer = "upperbody";
        private const float FadeIn = 0.07f, FadeOut = 0.15f, Wait = 0.6f, TakenUp = 0.25f, Empty = 0.2f, Slack = 0.12f, AimIn = 0.10f, AimOut = 0.18f;

        private static readonly int Casts = Animator.StringToHash(KnifeAttack.State);
        private static readonly int None = Animator.StringToHash("None");

        private readonly Player player;
        private readonly KnifeSet set;
        private readonly Animator animator;
        private readonly int layer;
        private readonly TorsoAim torso;
        private readonly GameObject[] fan = new GameObject[2];
        private RuntimeAnimatorController filled;
        private AnimationClip clip;
        private GameObject instance;
        private GameObject knife;
        private KnifeThrow throwing;
        private float asked;
        private float since;
        private float leaving;
        private bool begun;
        private bool seen;
        private bool gone;
        private float aim;

        public KnifeHold(Player player, KnifeSet set)
        {
            this.player = player;
            this.set = set;
            animator = player.m_animator;
            layer = animator.GetLayerIndex(Layer);
            torso = TorsoAim.Of(player.m_visual.transform);
        }

        /// <summary>The throws' clip is in this player's animator: their throws play from it.</summary>
        public bool Ready => filled != null && filled == animator.runtimeAnimatorController;

        /// <summary>
        /// Held, or the hand just emptied by its last knife: that throw is played out first. Its clip put away under it would
        /// leave the wand's in the state still playing, and the player in an attack for seconds.
        /// </summary>
        public bool Still() => InHand == set.Hash || (InHand == 0 && (throwing != null || Time.time < leaving));

        /// <summary>A throw has been called for and the animator has not taken it up: the game does not yet see an attack.</summary>
        public bool Waiting => throwing != null && !seen && Time.time - asked < TakenUp;

        private int InHand => player.m_visEquipment.m_currentRightItemHash;

        public void Begin(int index)
        {
            throwing = KnifeThrows.All[Mathf.Clamp(index, 0, KnifeThrows.All.Length - 1)];
            begun = seen = false;
            asked = Time.time;
        }

        public void Pace(float dt)
        {
        }

        public void Step()
        {
            Fill();
            Bind();
            float at = throwing != null ? Follow() : -1f;
            float want = throwing != null && at >= 0f && at < throwing.End - AimOut ? 1f : 0f;
            aim = Mathf.MoveTowards(aim, want, Time.deltaTime / (want > aim ? AimIn : AimOut));
            torso?.Turn(player, KnifeThrows.MadeFacing, Mathf.SmoothStep(0f, 1f, aim));
            Show(at);
        }

        public void End()
        {
            if (filled != null)
                PlayerControllers.Reset(player);
            filled = null;
        }

        private void Fill()
        {
            RuntimeAnimatorController now = animator.runtimeAnimatorController;
            if (filled == now || layer < 0)
                return;
            clip = KnifeThrows.Prepared();
            if (PlayerControllers.Put(player, clip))
                filled = now;
        }

        private void Bind()
        {
            GameObject now = player.m_visEquipment.m_rightItemInstance;
            if (now == instance)
                return;
            instance = now;
            GameObject Part(string name) => now != null ? GameMaterials.Find(now.transform, name)?.gameObject : null;
            knife = Part(KnifeItem.Model);
            fan[0] = Part(KnifeItem.FanLeft);
            fan[1] = Part(KnifeItem.FanRight);
        }

        /// <summary>The throw begun, followed and left: seconds into it, below 0 while the animator has not taken it up.</summary>
        private float Follow()
        {
            if (!Ready)
                return Over();
            if (!begun)
            {
                animator.CrossFadeInFixedTime(Casts, FadeIn, layer, throwing.Start);
                begun = true;
                since = Time.time;
                return -1f;
            }
            float at = At();
            if (at < 0f)
                return seen || Time.time - since > Wait ? Over() : -1f;
            seen = true;
            // With no knife left there is none to draw: the hand comes home soon after the last.
            if (at < (InHand == 0 ? throwing.Hit + Empty : throwing.End))
                return at;
            animator.CrossFadeInFixedTime(None, FadeOut, layer);
            leaving = Time.time + FadeOut + Slack;
            return Over();
        }

        private float Over()
        {
            throwing = null;
            return -1f;
        }

        /// <summary>
        /// Seconds into this throw by the animator's own time. The animator steps with the physics: until it has taken the
        /// fade up it still reads the throw before, whose time lies outside this one's.
        /// </summary>
        private float At()
        {
            AnimatorStateInfo state = animator.IsInTransition(layer) ? animator.GetNextAnimatorStateInfo(layer) : animator.GetCurrentAnimatorStateInfo(layer);
            if (state.shortNameHash != Casts)
                return -1f;
            float at = state.normalizedTime * clip.length - throwing.Start;
            return at >= -0.02f && at <= Time.time - since + Slack ? Mathf.Max(at, 0f) : -1f;
        }

        /// <summary>What is in the hand now: nothing between one knife leaving and the next drawn, three before a fan.</summary>
        private void Show(float at)
        {
            if (throwing == null)
                gone = false;
            else if (at >= throwing.Hit && at < throwing.Redraw)
                gone = true;
            else if (at >= 0f && at >= throwing.Draw)
                gone = false;
            bool fanned = throwing != null && throwing.Fan && at >= KnifeThrows.FanDrawn && at < throwing.Hit;
            int beside = fanned ? KnifeAttack.FanSize(player) - 1 : 0;
            Set(knife, !gone);
            Set(fan[0], beside > 0);
            Set(fan[1], beside > 1);
        }

        private static void Set(GameObject part, bool shown)
        {
            if (part != null && part.activeSelf != shown)
                part.SetActive(shown);
        }
    }
}
