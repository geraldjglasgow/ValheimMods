using EliteEquipment.Casters;
using UnityEngine;

namespace EliteEquipment.Weapons.Ranged
{
    /// <summary>
    /// Our reload in the game's reload state, for one player while they hold one of our crossbows: the clips put in that
    /// player's own slots (<see cref="PlayerControllers"/>), and the clip paced so it ends with the reload. The Crossbows
    /// skill cuts a reload down to half, which the game answers by cutting its clip short; ours is played faster instead, so
    /// no part of it is lost. The game's state has a fixed speed, so its time is set at every physics step, just before the
    /// animator takes it. The owner knows how far the reload is; the other machines are told how long one takes
    /// (<see cref="LastsKey"/> in the player's ZDO) and count for themselves.
    /// </summary>
    public sealed class CrossbowReload
    {
        public const string ReloadSlot = "Reload Crossbow";
        public const string DoneSlot = "Reload done";
        private const string DoneClip = "ee_reload_done";
        private const string Layer = "upperbody";
        private const float StateSpeed = 1.4f;
        // How quickly the clip is brought to where it should be, a second: it starts on its own time as the game fades it in.
        private const float Catch = 6f;

        private static readonly int State = Animator.StringToHash("Reload crossbow");
        private static readonly int Wanted = Animator.StringToHash("reload_crossbow");
        private static readonly int LastsKey = "ee_reload_seconds".GetStableHashCode();

        private readonly Player player;
        private readonly Animator animator;
        private readonly int layer;
        private readonly ReloadPlan plan;
        private RuntimeAnimatorController filled;
        private float at = -1f;
        private float since;
        private bool free;

        public CrossbowReload(Player player, ReloadPlan plan)
        {
            this.player = player;
            this.plan = plan;
            animator = player.m_animator;
            layer = animator.GetLayerIndex(Layer);
        }

        /// <summary>The clips in the player's slots, as soon as their animator plays their own copy; again when it changes.</summary>
        public void Fill()
        {
            RuntimeAnimatorController now = animator.runtimeAnimatorController;
            if (filled == now || layer < 0)
                return;
            ReloadSounds.FromClips((now as AnimatorOverrideController)?.runtimeAnimatorController ?? now);
            if (PlayerControllers.Put(player, ReloadSlot, RangedBundles.Clip(plan.Clip))
                && PlayerControllers.Put(player, DoneSlot, RangedBundles.Clip(DoneClip)))
                filled = now;
        }

        /// <summary>The game's own clips back, the crossbow put away.</summary>
        public void Empty()
        {
            if (filled == null)
                return;
            PlayerControllers.Reset(player, ReloadSlot);
            PlayerControllers.Reset(player, DoneSlot);
            filled = null;
        }

        /// <summary>Clip seconds into the reload, below 0 while there is none.</summary>
        public float Clock()
        {
            if (layer < 0)
                return -1f;
            AnimatorStateInfo state = animator.GetCurrentAnimatorStateInfo(layer);
            if (state.shortNameHash != State)
            {
                if (!animator.IsInTransition(layer))
                    return -1f;
                state = animator.GetNextAnimatorStateInfo(layer);
                if (state.shortNameHash != State)
                    return -1f;
            }
            return Mathf.Clamp01(state.normalizedTime) * plan.Seconds;
        }

        /// <summary>
        /// Each physics step: the clip moved on by its share of the reload. Its time is set only every other step, and never
        /// once the game has ended the reload: setting it is asking for the state, and asked for at every step it might win
        /// over the game's own way out of it, with the player reloading for good.
        /// </summary>
        public void Pace(float dt)
        {
            float clock = Clock();
            if (clock < 0f || filled == null)
            {
                at = -1f;
                return;
            }
            if (at < 0f)
                Tell();
            since = at < 0f ? 0f : since + dt;
            // While the game fades it in or out the clip runs on its own: setting its time would cut the fade off.
            if (at < 0f || animator.IsInTransition(layer) || !animator.GetBool(Wanted))
            {
                at = clock / plan.Seconds;
                return;
            }
            at += dt / Lasts();
            at = Mathf.Clamp01(at + (Goal() - at) * Mathf.Min(1f, dt * Catch));
            free = !free;
            if (!free)
                animator.Play(State, layer, Mathf.Max(0f, at - dt * StateSpeed / plan.Seconds));
        }

        /// <summary>How far the reload is, 0 to 1.</summary>
        private float Goal()
        {
            Player.MinorActionData action = Action();
            if (action != null)
                return Mathf.Clamp01(action.m_time / Mathf.Max(0.1f, action.m_duration));
            return player == Player.m_localPlayer ? 1f : Mathf.Clamp01(since / Lasts());
        }

        /// <summary>How long this reload takes, in seconds.</summary>
        private float Lasts()
        {
            Player.MinorActionData action = Action();
            if (action != null)
                return Mathf.Max(0.2f, action.m_duration);
            return player.m_nview.IsValid() ? Mathf.Max(0.2f, player.m_nview.GetZDO().GetFloat(LastsKey, plan.Seconds)) : plan.Seconds;
        }

        /// <summary>The local player's running reload; null for others.</summary>
        private Player.MinorActionData Action()
        {
            if (player != Player.m_localPlayer || player.m_actionQueue.Count == 0)
                return null;
            Player.MinorActionData first = player.m_actionQueue[0];
            return first.m_type == Player.MinorActionData.ActionType.Reload ? first : null;
        }

        /// <summary>The owner tells the others how long it takes, when that has changed.</summary>
        private void Tell()
        {
            Player.MinorActionData action = Action();
            if (action == null || !player.m_nview.IsValid() || !player.m_nview.IsOwner())
                return;
            ZDO zdo = player.m_nview.GetZDO();
            if (Mathf.Abs(zdo.GetFloat(LastsKey) - action.m_duration) > 0.01f)
                zdo.Set(LastsKey, action.m_duration);
        }
    }
}
