using PatchGuard;
using UnityEngine;

namespace Broadside
{
    /// <summary>
    /// A player on the ratlines as every screen draws him (<see cref="KwRatlines"/>): his hands and feet on the rungs, stepping
    /// up them as he goes (<see cref="KwRatGait"/>), put there after the animator (<see cref="KwRatLimb"/>). Who climbs is read from what the game syncs of him already: he holds on as
    /// to a ship's mast (its "attach_mast") and his place is on some mast's web here; so nothing is sent for it. Every
    /// player here is looked at four times a second while any climbable rigging is; one that climbs has this until he is
    /// off it.
    /// </summary>
    public sealed class KwRatPose : MonoBehaviour
    {
        // How far off the web's lane his hands and feet are fully on it, and not at all; how fast they take hold and let go.
        private const float Close = 0.12f, Far = 0.6f, Ease = 6f, Look = 0.25f;
        private static readonly int Holding = ZSyncAnimation.GetHash("attach_mast");

        private Player player = null!;
        private KwRatLimb[] limbs = new KwRatLimb[0];
        private KwRatlines? web;
        private float weight, looked;
        private bool broken;

        /// <summary>From now on every player here is looked at for a climb; once a game.</summary>
        public static void Watch() => KwRatWatch.Begin();

        /// <summary>A player's hands and feet put on the ratlines while he climbs; nothing when his model lacks a limb.</summary>
        public static void On(Player player)
        {
            if (player.TryGetComponent(out KwRatPose _))
                return;
            KwRatLimb[]? limbs = KwRatLimb.Of(player);
            if (limbs == null)
                return;
            KwRatPose made = player.gameObject.AddComponent<KwRatPose>();
            (made.player, made.limbs) = (player, limbs);
        }

        /// <summary>Whether a player holds on as a climber does, on some web here.</summary>
        public static bool Climbing(Player player) => !player.IsDead() && player.m_animator != null && player.m_animator.GetBool(Holding) && Nearest(player) != null;

        // The web whose lane a player is on or by; null for none.
        private static KwRatlines? Nearest(Player player)
        {
            KwRatlines? best = null;
            float nearest = Far * 1.5f;
            foreach (KwRatlines web in KwRatlines.All)
            {
                float off = Off(web, player.transform.position);
                if (off < nearest)
                    (best, nearest) = (web, off);
            }
            return best;
        }

        // How far a point is from the lane a climber goes up on a web.
        private static float Off(KwRatlines web, Vector3 world)
        {
            Vector3 feet = web.Kit(world);
            return (feet - web.Web.Root(web.Web.HeightOf(feet))).magnitude;
        }

        // After the animator; a throw is reported once and stops this pose, rather than once a frame.
        private void LateUpdate()
        {
            if (broken)
                return;
            broken = true;
            Guard.Run("Broadside ratline pose", static p => p.Pose(), this);
            broken = false;
        }

        private void Pose()
        {
            bool holds = player.m_animator.GetBool(Holding) && !player.IsDead();
            if (holds && (web == null || Time.time > looked))
                (web, looked) = (Nearest(player), Time.time + Look);
            float near = holds && web != null ? 1f - Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(Close, Far, Off(web, player.transform.position))) : 0f;
            weight = Mathf.MoveTowards(weight, near, Ease * Time.deltaTime);
            if (weight > 0.001f && web != null)
                Limbs(web);
            else if (!holds || web == null)
                Destroy(this);
        }

        // Each hand's grip on its rung, each foot's sole on its.
        private void Limbs(KwRatlines on)
        {
            KwRatWeb w = on.Web;
            float z = w.HeightOf(on.Kit(player.transform.position));
            Transform body = player.transform;
            foreach (KwRatLimb limb in limbs)
            {
                Vector3 at = limb.IsLeg ? KwRatGait.Foot(w, z, limb.Right) + w.Out * KwRatLimb.Heel + w.Up * KwRatLimb.Ankle : KwRatGait.Hand(w, z, limb.Right) + w.Out * KwRatLimb.Palm;
                limb.Reach(on.World(at), weight, body);
            }
        }
    }

    /// <summary>Four times a second, while any climbable rigging is loaded, every player here looked at for a climb (<see cref="KwRatPose"/>).</summary>
    internal sealed class KwRatWatch : MonoBehaviour
    {
        private const float Every = 0.25f;
        private static KwRatWatch? ticker;
        private float next;

        public static void Begin()
        {
            if (ticker != null)
                return;
            GameObject made = new GameObject("Broadside_RatlineWatch");
            DontDestroyOnLoad(made);
            ticker = made.AddComponent<KwRatWatch>();
        }

        private void Update()
        {
            if (Time.time < next)
                return;
            next = Time.time + Every;
            if (KwRatlines.All.Count > 0)
                Guard.Run("Broadside ratline watch", static w => w.Look(), this);
        }

        private void Look()
        {
            foreach (Player player in Player.GetAllPlayers())
            {
                if (player != null && !player.TryGetComponent(out KwRatPose _) && KwRatPose.Climbing(player))
                    KwRatPose.On(player);
            }
        }
    }
}
