using PatchGuard;
using UnityEngine;

namespace Broadside
{
    /// <summary>
    /// A harpoon mount's line, on every peer that has the mount (a dedicated server too). What it holds is in the mount's
    /// own ZDO, written by its owner only: the creature (<see cref="FishKey"/>), the line's length (<see cref="LengthKey"/>)
    /// and when it was struck (<see cref="AtKey"/>, the network clock). The harpoon is flown on the gunner's game, which
    /// owns the mount while he mans it, so a strike is written there at once; should it have changed hands in flight, its
    /// owner is asked (<see cref="StruckCall"/>). From that ZDO alone each body is pulled on the game that owns it: the
    /// creature toward the ship on the creature's owner, the ship toward the creature on the ship's owner
    /// (<see cref="KwHarpoonPull"/>), and every screen draws the line (<see cref="KwHarpoonLook"/>). The mount's owner lets
    /// it go when it is stretched too far, when the creature is dead or gone, or after <see cref="Longest"/>. Its gunner
    /// reels it in by holding attack, for stamina, and lets go with the secondary attack (<see cref="Buttons"/>).
    /// </summary>
    public sealed class KwHarpoonLine : MonoBehaviour
    {
        public const string FishKey = "bs_harpoon_fish", LengthKey = "bs_harpoon_length", AtKey = "bs_harpoon_at", StruckCall = "BS_Harpoon_Struck";
        private static readonly System.Collections.Generic.KeyValuePair<int, int> Fish = ZDO.GetHashZDOID(FishKey);
        private static readonly int Length = LengthKey.GetStableHashCode(), At = AtKey.GetStableHashCode();

        // Seconds a line holds at most; a creature not found is given up after; between two writes of a reeled length; of
        // a held attack button counted on; the stamina a second of reeling takes.
        private const float Longest = 600f, Lost = 3f, WriteEvery = 0.1f, Held = 0.1f, Stamina = 6f;

        private readonly KwHarpoonLook look = new KwHarpoonLook();
        private ZNetView? view;
        private Character? fish;
        private ZDOID held = ZDOID.None;
        private Transform? on;
        private Ship? ship;
        private float seenAt, looked, reelAt = -1f, length, wrote;
        private bool broken;

        public KwArm Arm { get; private set; } = null!;

        public KwHarpoonTier Tier { get; private set; } = null!;

        /// <summary>Whether its line is out, made fast to something.</summary>
        public bool Out => view != null && view.IsValid() && !view.GetZDO().GetZDOID(Fish).IsNone();

        /// <summary>What it holds in this game's scene; null for none.</summary>
        public Character? Caught => fish;

        /// <summary>How near the line is to parting, 0 to 1.</summary>
        public float Strain => fish != null ? Mathf.Clamp01(Stretch() / Tier.Break) : 0f;

        private void Awake()
        {
            (Arm, view) = (GetComponent<KwArm>(), GetComponent<ZNetView>());
            KwHarpoonTier? tier = KwArmory.Arm(Arm.Id)?.Harpoon;
            if (tier == null || view == null || view.GetZDO() == null)
            {
                enabled = false;
                return;
            }
            Tier = tier;
            view.Register<ZDOID, float>(StruckCall, (_, struck, far) => Guard.Run("Broadside harpoon", () => Take(struck, far)));
        }

        private void OnDestroy() => look.Destroy();

        // A throw is reported once and stops this line, rather than once a step.
        private void FixedUpdate()
        {
            if (broken || Arm.Frame == null)
                return;
            broken = true;
            Guard.Run("Broadside harpoon line", static l => l.Step(Time.fixedDeltaTime), this);
            broken = false;
        }

        private void LateUpdate()
        {
            if (broken || !KwShipBody.Drawn || Arm.Frame == null)
                return;
            broken = true;
            Guard.Run("Broadside harpoon look", static l => l.look.Draw(l, l.fish, l.length), this);
            broken = false;
        }

        private void Step(float dt)
        {
            if (!view!.IsValid())
                return;
            ZDO zdo = view.GetZDO();
            ZDOID now = zdo.GetZDOID(Fish);
            if (now.IsNone())
            {
                (fish, held) = (null, now);
                return;
            }
            Find(now);
            bool mine = view.IsOwner();
            if (!mine || Time.time - reelAt > Held)
                length = zdo.GetFloat(Length, Tier.Range);
            if (mine && !Holds(zdo) || fish == null)
                return;
            if (mine)
                Reel(zdo, dt);
            Pull(Stretch(), dt);
        }

        // The creature its ZDO names, looked for again a few times a second while this game does not have it.
        private void Find(ZDOID now)
        {
            if (now != held)
                (held, fish, seenAt, looked) = (now, null, Time.time, 0f);
            if (fish != null)
            {
                seenAt = Time.time;
                return;
            }
            if (Time.time < looked)
                return;
            looked = Time.time + 0.25f;
            GameObject? found = ZNetScene.instance != null ? ZNetScene.instance.FindInstance(now) : null;
            fish = found != null ? found.GetComponent<Character>() : null;
        }

        // On the mount's owner: whether the line still holds; else it is let go, its crew told why.
        private bool Holds(ZDO zdo)
        {
            if (fish == null)
                return Time.time - seenAt < Lost || LetGo(null);
            if (fish.IsDead())
                return LetGo(null);
            if (KwHarpoonPull.Parts(Tier, Stretch()))
                return LetGo("$msg_harpoon_linebroke");
            return Since(zdo) < Longest || LetGo(fish.m_name + " $msg_harpoon_released");
        }

        // The gunner's reeling: the line shorter while he holds attack and has the breath for it, written ten times a second.
        private void Reel(ZDO zdo, float dt)
        {
            Player? gunner = Player.m_localPlayer;
            if (Time.time - reelAt > Held || gunner == null || !Arm.HeldBy(gunner) || !gunner.HaveStamina())
                return;
            float reeled = KwHarpoonPull.Reeled(Tier, length, Distance(), dt);
            if (reeled >= length)
                return;
            gunner.UseStamina(Stamina * dt);
            length = reeled;
            if (Time.time - wrote < WriteEvery)
                return;
            wrote = Time.time;
            zdo.Set(Length, length);
        }

        // Each body on the game that owns it: the creature drawn in (level, as the game's harpoon draws; not one standing on
        // a ship or sitting), the ship pulled toward it where the mount stands.
        private void Pull(float stretch, float dt)
        {
            if (stretch <= 0f)
                return;
            Vector3 way = (Arm.Muzzle.position - fish!.GetCenterPoint()).normalized;
            if (fish.IsOwner() && fish.GetStandingOnShip() == null && !fish.IsAttached())
                fish.m_body.AddForce(new Vector3(way.x, Mathf.Min(0f, way.y), way.z) * KwHarpoonPull.Creature(Tier, stretch), ForceMode.VelocityChange);
            Ship? under = Under();
            if (under != null && under.IsOwner() && under.m_body != null)
                under.m_body.AddForceAtPosition(way * (-KwHarpoonPull.Ship(Tier, stretch, under.m_body.mass) * dt), Arm.transform.position, ForceMode.Impulse);
        }

        // The ship it rides now (its parent, looked up again only when that changes).
        private Ship? Under()
        {
            if (transform.parent != on)
                (on, ship) = (transform.parent, transform.parent != null ? transform.parent.GetComponent<Ship>() : null);
            return ship;
        }

        private float Distance() => Vector3.Distance(Arm.Muzzle.position, fish!.GetCenterPoint());

        private float Stretch() => Distance() - length;

        /// <summary>On the game that flew the harpoon: what it struck made fast, unless it is a boss or too far off.</summary>
        public void Strike(Character struck)
        {
            float far = Vector3.Distance(Arm.Muzzle.position, struck.GetCenterPoint());
            if (struck.IsBoss() || struck.IsDead())
                return;
            if (far > Tier.Range)
                Tell("$msg_harpoon_targettoofar");
            else if (view!.IsOwner())
                Take(struck.GetZDOID(), far);
            else
                view.InvokeRPC(StruckCall, struck.GetZDOID(), far);
            if (far <= Tier.Range)
                Tell(struck.m_name + " $msg_harpoon_harpooned");
        }

        // On the mount's owner: a strike written, unless its line holds something already.
        private void Take(ZDOID struck, float far)
        {
            if (view == null || !view.IsOwner() || Out)
                return;
            ZDO zdo = view.GetZDO();
            length = Mathf.Clamp(far, KwHarpoonPull.Shortest, Tier.Range);
            zdo.Set(Length, length);
            zdo.Set(At, ZNet.instance != null ? ZNet.instance.GetTime().Ticks : 1L);
            zdo.Set(Fish, struck);
        }

        // On the mount's owner: nothing held any more. Always false: the line no longer holds.
        private bool LetGo(string? words)
        {
            view!.GetZDO().Set(Fish, ZDOID.None);
            (fish, held) = (null, ZDOID.None);
            if (words != null)
                Tell(words);
            return false;
        }

        // Seconds since the strike, by the network clock.
        private static float Since(ZDO zdo) => ZNet.instance == null ? 0f : (float)((ZNet.instance.GetTime().Ticks - zdo.GetLong(At, 0L)) / 1e7);

        /// <summary>The gunner's attack buttons while its line is out: held attack reels in, the secondary attack lets go; false with no line out (they fire it).</summary>
        public bool Buttons(Player gunner, bool attack, bool attackHold, bool secondary)
        {
            if (!Out)
                return false;
            if (secondary && view!.IsOwner())
                LetGo((fish != null ? fish.m_name : "") + " $msg_harpoon_released");
            else if (attack || attackHold)
                reelAt = Time.time;
            return true;
        }

        // Words for the gunner, or for whoever stands on its ship where this game owns the mount.
        private void Tell(string words)
        {
            Player? me = Player.m_localPlayer;
            if (me != null && Vector3.Distance(me.transform.position, transform.position) < 12f)
                me.Message(MessageHud.MessageType.Center, words);
        }
    }
}
