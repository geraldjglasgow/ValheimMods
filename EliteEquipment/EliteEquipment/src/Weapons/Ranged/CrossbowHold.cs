using UnityEngine;

namespace EliteEquipment.Weapons.Ranged
{
    /// <summary>
    /// One of our crossbows in one player's hands, on every machine that draws them: the right hand kept on it
    /// (<see cref="CrossbowHand"/>), the string, limbs, lever, claw and bolt moved by the reload clip's own time and by the
    /// game's loaded flag (which it shares), the reload's sounds. Nothing here goes over the network but the reload's length.
    /// </summary>
    public sealed class CrossbowHold : IRangedHold
    {
        // How the string and limbs settle after the shot: how far past rest they spring, how fast that dies, how fast it shakes.
        private const float Spring = 0.11f, Dies = 15f, Shakes = 70f, Settled = 0.5f;
        // Where the bolt's nock is behind the fist, and how long before it is laid it swings into the groove.
        private const float Behind = 0.18f, Swing = 0.17f;

        private readonly Player player;
        private readonly CrossbowSet set;
        private readonly ReloadPlan plan;
        private readonly CrossbowReload reload;
        private readonly CrossbowHand hand;
        private GameObject instance;
        private CrossbowModel model;
        private bool wasLoaded;
        private float shotAt = -10f;
        private float heard = -1f;

        public CrossbowHold(Player player, CrossbowSet set)
        {
            this.player = player;
            this.set = set;
            plan = ReloadPlans.Of(set.Reload);
            reload = new CrossbowReload(player, plan);
            hand = CrossbowHand.Of(player.m_visual.transform);
        }

        public bool Still() => player.m_visEquipment.m_currentLeftItemHash == set.Hash;

        public void Step()
        {
            reload.Fill();
            Bind();
            if (model == null)
                return;
            float time = reload.Clock();
            bool loaded = Loaded(time);
            hand?.Apply(player.transform, model, plan, time);
            if (time < 0f)
                Quiet(loaded);
            else
                Reloading(time);
            Sounds(time);
        }

        public void Pace(float dt) => reload.Pace(dt);

        public void End() => reload.Empty();

        private void Bind()
        {
            GameObject now = player.m_visEquipment.m_leftItemInstance;
            if (now == instance)
                return;
            instance = now;
            model = CrossbowModel.In(now != null ? now.transform : null);
        }

        private bool Loaded(float time)
        {
            bool loaded = player.IsWeaponLoaded();
            if (wasLoaded && !loaded && time < 0f)
                shotAt = Time.time;
            wasLoaded = loaded;
            return loaded;
        }

        /// <summary>Spanned with a bolt in it, or let go; just after the shot the bow shakes itself out.</summary>
        private void Quiet(bool loaded)
        {
            float since = Time.time - shotAt;
            float drawn = loaded ? 1f : since < Settled ? -Spring * Mathf.Exp(-Dies * since) * Mathf.Cos(Shakes * since) : 0f;
            model.Pose(drawn, 0f, 1f);
            model.Bolt(loaded);
        }

        private void Reloading(float time)
        {
            model.Pose(plan.Drawn(model.Shape, time), plan.Turned(time), plan.Claw(model.Shape, time));
            if (time >= plan.Taken && time < plan.Laid && hand != null)
                model.BoltIn(hand.Fist, Behind, Track.Ease(time, plan.Laid - Swing, plan.Laid));
            else
                model.Bolt(time >= plan.Laid);
        }

        private void Sounds(float time)
        {
            if (time >= 0f)
            {
                foreach ((float at, ReloadSound sound) in plan.Sounds)
                {
                    if (heard < at && time >= at)
                        ReloadSounds.Play(sound, model.Root.position);
                }
            }
            heard = time;
        }
    }
}
