using PatchGuard;
using UnityEngine;

namespace Broadside
{
    /// <summary>
    /// A ram on its ship's stem, on every peer. Only the game that runs the ship's physics (its owner) strikes: while the
    /// ship drives ahead fast enough it feels a little way ahead of the ram's point, and the first creature or other ship
    /// there takes one blow (<see cref="KwRamBlow"/>, by how fast the two close, the ship's weight and the ram's tier),
    /// sent the game's way to that thing's own owner with the helmsman as the attacker; then nothing for
    /// <see cref="KwRamBlow.Cooldown"/>. Whom it may hurt is the game's projectile rule for its helmsman
    /// (<see cref="KwShipHitTakers.Hurts"/>), and another ship only when someone aboard it may be hurt, or, with nobody
    /// aboard, when the helmsman has PvP on. The ship itself is spared the game's knocks while it drives through what it
    /// struck (<see cref="KwRamSpare"/>); the ram wears a little instead. Nothing is kept or sent but the hits. On a screen its two
    /// straps are laid along the hull's own sides once, as it comes aboard.
    /// </summary>
    public sealed class KwRam : MonoBehaviour, Hoverable
    {
        // Physics steps between two looks ahead; how wide it feels; how fast a speed just lost is forgotten, m/s a second
        // (the ship has slowed on what it struck before the look).
        private const int EverySteps = 3;
        private const float Wide = 0.55f, Forget = 10f;

        private static readonly Collider[] met = new Collider[48];
        private static int mask;

        private KwAboardShip? aboard;
        private ZNetView? view;
        private KwRamTier? tier;
        private float fast, ready;
        private int steps;
        private bool broken;

        private void Awake()
        {
            view = GetComponent<ZNetView>();
            tier = KwRamTiers.Of(Utils.GetPrefabName(gameObject));
            if (view == null || view.GetZDO() == null || tier == null)
            {
                enabled = false;
                return;
            }
            aboard = new KwAboardShip(this);
            mask = mask != 0 ? mask : LayerMask.GetMask("character", "character_net", "character_noenv", "vehicle");
        }

        // A throw is reported once and stops this ram, rather than once a step.
        private void FixedUpdate()
        {
            if (broken)
                return;
            broken = true;
            Guard.Run("Broadside ram", static r => r.Step(Time.fixedDeltaTime), this);
            broken = false;
        }

        private void Step(float dt)
        {
            if (aboard!.Look())
                Board();
            if (!aboard.Mine)
                return;
            fast = Mathf.Max(aboard.Game!.GetSpeed(), fast - Forget * dt);
            if (fast < KwRamBlow.Least || Time.time < ready || ++steps % EverySteps != 0)
                return;
            Feel(fast * dt * EverySteps);
        }

        // Aboard (or off) a ship: its straps laid along its sides.
        private void Board()
        {
            fast = 0f;
            if (aboard!.On != null && KwShipBody.Drawn)
                Lay(aboard.On);
        }

        private void Lay(KwShipRiders ship)
        {
            Vector3 at = ship.transform.InverseTransformPoint(transform.position);
            foreach ((string name, float side) in new[] { (KwRams.StrapLeft, 1f), (KwRams.StrapRight, -1f) })
            {
                Transform? strap = transform.Find(name);
                // kit y (port) is the ship's -x
                float? half = strap != null ? KwHullProbe.Side(ship, -side, at.y, at.z - KwRams.Strap) : null;
                if (strap != null && half.HasValue)
                    strap.localRotation = KwRams.Turned(side, Mathf.Clamp(Mathf.Atan2(half.Value - 0.06f, KwRams.Strap) * Mathf.Rad2Deg, 0f, 70f));
            }
        }

        // What lies just ahead of its point: the first thing it may strike takes the blow.
        private void Feel(float ahead)
        {
            Vector3 way = transform.forward, point = transform.position + way * KwRams.Reach;
            int count = Physics.OverlapCapsuleNonAlloc(point, point + way * (0.25f + ahead), Wide, met, mask, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < count; i++)
            {
                Rigidbody? body = met[i].attachedRigidbody;
                if (body == null || body == aboard!.Game!.m_body)
                    continue;
                float closing = fast - Vector3.Dot(body.linearVelocity, way);
                if (closing >= KwRamBlow.Least && Strike(met[i], body, closing, point, way))
                    return;
            }
        }

        private bool Strike(Collider at, Rigidbody body, float closing, Vector3 point, Vector3 way)
        {
            Player? helm = Player.GetPlayer(aboard!.Game!.m_shipControlls != null ? aboard.Game.m_shipControlls.GetUser() : 0L);
            float damage = KwRamBlow.Damage(tier!.Damage, closing, aboard.Game.m_body.mass);
            Character? creature = body.GetComponent<Character>();
            if (creature != null)
            {
                if (creature.IsDead() || creature.GetStandingOnShip() == aboard.Game || !KwShipHitTakers.Hurts(helm, creature))
                    return false;
                creature.Damage(Blow(damage, closing, at, point, way, helm));
            }
            else if (body.TryGetComponent(out Ship other) && body.TryGetComponent(out WearNTear wear) && Hurts(helm, other))
                wear.Damage(Blow(damage * KwRamBlow.OnShips, closing, at, at.ClosestPoint(point), way, helm));
            else
                return false;
            Struck(point, way);
            return true;
        }

        // Another ship: when someone aboard it may be hurt; with nobody aboard, when the helmsman has PvP on.
        private static bool Hurts(Player? helm, Ship other)
        {
            foreach (Player player in other.m_players)
            {
                if (player != null && KwShipHitTakers.Hurts(helm, player))
                    return true;
            }
            return other.m_players.Count == 0 && helm != null && helm.IsPVPEnabled();
        }

        // Half crushing, half piercing, along the ship's way, the helmsman's doing.
        private static HitData Blow(float damage, float closing, Collider at, Vector3 point, Vector3 way, Player? helm)
        {
            HitData hit = new HitData
            {
                m_damage = new HitData.DamageTypes { m_blunt = damage * 0.5f, m_pierce = damage * 0.5f },
                m_pushForce = closing * 12f,
                m_staggerMultiplier = 2f,
                m_point = point,
                m_dir = way,
                m_hitCollider = at,
                m_hitType = HitData.HitType.Boat,
            };
            if (helm != null)
                hit.SetAttacker(helm);
            return hit;
        }

        // A strike made: the next one later, its ship spared the knocks, the ram worn a little, the crash heard.
        private void Struck(Vector3 point, Vector3 way)
        {
            ready = Time.time + KwRamBlow.Cooldown;
            KwRamSpare.Spare(aboard!.Game!);
            GameObject? crash = ZNetScene.instance != null ? ZNetScene.instance.GetPrefab("sfx_ship_impact") : null;
            if (crash != null)
                Instantiate(crash, point, Quaternion.identity);
            HitData worn = new HitData { m_damage = new HitData.DamageTypes { m_damage = tier!.Health * KwRamBlow.Wear }, m_point = point, m_dir = -way, m_hitType = HitData.HitType.Boat };
            GetComponent<WearNTear>()?.Damage(worn);
        }

        public string GetHoverText() => tier != null ? tier.Label : "";

        public string GetHoverName() => tier != null ? tier.Label : "";

        public float GetHoverOffset() => 0f;
    }
}
