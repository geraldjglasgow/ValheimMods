using System;
using PatchGuard;
using UnityEngine;

namespace Broadside
{
    /// <summary>
    /// The local player on a mast's ratlines (<see cref="KwRatlines"/>): he goes up and down them at his own pace with forward
    /// and back (faster running), stops anywhere and looks about, and steps off onto the platform at the top or the deck at
    /// the bottom by climbing on, or E there; jump lets go. He is held the way the game holds a player to a ship's mast
    /// (<c>Player.AttachStart</c>, its own "attach_mast"), to a point of this climb's own under the ship, which goes up and
    /// down the web: so the ship carries him however it moves, and the game's own sync gives every other peer his place on
    /// it. He is let go at once, never left hanging: dead, teleporting, let go or taken elsewhere by anything else, the ship
    /// sinking, over on its side or gone, its mast shot down; ropes tied on again (a sea edit) are found again, and when
    /// they do not come back he is put on the deck. However he comes off, he takes no harm from the fall
    /// (<see cref="KwSoftLanding"/>). His hands and feet are <see cref="KwRatPose"/>'s. Nothing is sent.
    /// </summary>
    public sealed class KwRatClimber : MonoBehaviour
    {
        private const string Holding = "attach_mast";
        private const float Pace = 1.15f, Fast = 1.9f, Laden = 0.6f, Settle = 0.7f, Pause = 0.15f, Nearly = 1.2f;

        private Player me = null!;
        private KwRatlines? web;
        private Transform carrier = null!;
        private KwRatWatchful watch = null!;
        private KwRatGlide? glide;
        private bool off, armed, run;
        private float z, input, way, held;
        private Vector3 last, landing;
        private Vector3? stood;

        /// <summary>The local player's climb now, if any.</summary>
        public static KwRatClimber? Mine { get; private set; }

        /// <summary>How fast the climb itself moves him, in the world, over what carries him.</summary>
        public Vector3 Velocity { get; private set; }

        /// <summary>The player put on a side's ratlines, at a height up them; false when he cannot be now.</summary>
        public static bool Begin(Player me, KwRatlines web, float z)
        {
            if (Mine != null || me.IsAttached() || me.IsDead() || me.IsTeleporting() || me.InBed() || me.GetDoodadController() != null || !web.Standing)
                return false;
            GameObject point = new GameObject("ratline_climber");
            point.transform.SetParent(web.Carrier, false);
            point.transform.SetPositionAndRotation(me.transform.position, me.transform.rotation);
            KwRatClimber made = point.AddComponent<KwRatClimber>();
            made.Take(me, web, Mathf.Clamp(z, web.Web.Low, web.Web.High));
            if (me.InEmote())
                me.StopEmote();
            me.AttachStart(point.transform, null, true, false, web.Carrier.GetComponent<Ship>() != null, Holding, Vector3.zero);
            if (!made.Holds)
            {
                Destroy(point);
                return false;
            }
            Mine = made;
            KwRatPose.On(me);
            me.Message(MessageHud.MessageType.TopLeft, Localization.instance.Localize("Climb with $KEY_Forward and $KEY_Backward, let go with $KEY_Jump"));
            return true;
        }

        private void Take(Player player, KwRatlines on, float height)
        {
            (me, web, carrier, z) = (player, on, on.Carrier, KwRatGait.Rest(on.Web, height, 0f));
            watch = new KwRatWatchful(on);
            armed = me.GetRightItem() != null || me.GetLeftItem() != null;
            me.m_autoRun = false;
            last = transform.localPosition;
            Rigidbody? body = carrier.GetComponent<Rigidbody>();
            if (me.IsOnGround() && (body == null || me.m_lastGroundBody == body))
                stood = last;
            glide = new KwRatGlide(transform, Local(on, z), Turned(on.Facing), 0.15f);
        }

        // A turn in the world in the frame of what carries him.
        private Quaternion Turned(Quaternion world) => Quaternion.Inverse(carrier.rotation) * world;

        // The place on the web at a height, in the frame of what carries it.
        private Vector3 Local(KwRatlines on, float height) => carrier.InverseTransformPoint(on.World(on.Web.Root(height)));

        /// <summary>Whether the game still holds him to this climb, alive and here.</summary>
        private bool Holds => me != null && me == Player.m_localPlayer && !me.IsDead() && !me.IsTeleporting() && me.m_attached && me.m_attachPoint == transform;

        /// <summary>Whether this is the player climbing here.</summary>
        public bool Climbs(Player player) => ReferenceEquals(player, me);

        /// <summary>His controls this physics step: forward and back, run, jump.</summary>
        public void Steer(Vector3 move, bool running, bool jump)
        {
            (input, run) = (Mathf.Abs(move.z) > 0.1f ? Mathf.Clamp(move.z, -1f, 1f) : 0f, running);
            if (jump && glide == null)
                Jump();
        }

        // A throw is reported once and lets him go, rather than once a step.
        private void FixedUpdate()
        {
            if (Mine != this)
                return;
            try
            {
                Guard.Run("Broadside ratline climb", static c => c.Step(Time.fixedDeltaTime), this);
            }
            catch (Exception)
            {
                Free();
            }
        }

        private void Step(float dt)
        {
            if (!Holds)
            {
                Free();
                return;
            }
            web = watch.Web(web, dt);
            string? why = watch.Lost(web, me, dt);
            if (why != null)
                Fall(why, Vector3.zero);
            else if (watch.Gone)
                Down();
            else if (glide != null)
                Glide(dt);
            else if (web != null)
                Climb(web, dt);
        }

        // Up or down by his controls, else on to where every hand and foot rests; held at an end, off there.
        private void Climb(KwRatlines on, float dt)
        {
            KwRatWeb w = on.Web;
            z = Mathf.Clamp(z, w.Low, w.High);
            float pace = (run ? Fast : Pace) * (me.IsEncumbered() ? Laden : 1f) * w.Up.z;
            if (input != 0f)
                (z, way) = (Mathf.Clamp(z + input * pace * dt, w.Low, w.High), Mathf.Sign(input));
            else
                z = Mathf.MoveTowards(z, KwRatGait.Rest(w, z, way), Settle * dt);
            Place(Local(on, z), Turned(on.Facing), dt);
            bool end = input > 0f && z >= w.High - 0.001f && on.Floor != null || input < 0f && z <= w.Low + 0.001f;
            held = end ? held + dt : 0f;
            if (held > Pause)
                Off(input > 0f);
        }

        // Onto the web, or off it to where he lands.
        private void Glide(float dt)
        {
            (Vector3 at, Quaternion turn, bool there) = glide!.Step(dt);
            Place(at, turn, dt);
            if (!there)
                return;
            glide = null;
            if (off)
                Land();
        }

        private void Place(Vector3 at, Quaternion turn, float dt)
        {
            transform.SetLocalPositionAndRotation(at, turn);
            (Velocity, last) = (carrier.TransformVector(at - last) / dt, at);
        }

        /// <summary>The hover's words while he climbs.</summary>
        public string Words
        {
            get
            {
                string climb = "[<color=yellow><b>$KEY_Forward</b></color>] [<color=yellow><b>$KEY_Backward</b></color>] Climb\n[<color=yellow><b>$KEY_Jump</b></color>] Let go";
                string? to = web == null || glide != null ? null : AtTop(web) ? "Step onto the platform" : AtFoot(web) ? "Step onto the deck" : null;
                return to == null ? climb : climb + $"\n[<color=yellow><b>$KEY_Use</b></color>] {to}";
            }
        }

        private bool AtTop(KwRatlines on) => on.Floor != null && z > on.Web.High - Nearly;

        private bool AtFoot(KwRatlines on) => z < on.Web.Low + Nearly;

        /// <summary>E on the web while climbing: off onto the platform or the deck when he is near it.</summary>
        public void StepOff()
        {
            if (web != null && glide == null && (AtTop(web) || AtFoot(web)))
                Off(AtTop(web));
        }

        private void Off(bool top)
        {
            Vector3 to = top ? KwRatLanding.Top(web!) : KwRatLanding.Deck(web!, me, stood);
            Vector3 inward = web!.Way(-web.Web.Out);
            Quaternion facing = Quaternion.LookRotation(new Vector3(inward.x, 0f, inward.z).normalized);
            (off, landing) = (true, carrier.InverseTransformPoint(to));
            glide = new KwRatGlide(transform, landing, Turned(facing), 0.35f);
        }

        // Low down, a hop onto the deck; else he drops, pushing off inboard, so he comes down on the deck.
        private void Jump()
        {
            if (web != null && AtFoot(web))
                Off(false);
            else
                Fall("", web != null ? web.Way(new Vector3(0f, -web.Web.Side, 0f)) : Vector3.zero);
        }

        // Let go where he is, a little push given, and told why.
        private void Fall(string why, Vector3 push)
        {
            Player player = me;
            Vector3 speed = player.m_body.linearVelocity - Velocity + push;
            Free();
            player.m_body.linearVelocity = speed;
            if (why.Length > 0)
                player.Message(MessageHud.MessageType.Center, why);
        }

        /// <summary>Put on the deck at the rigging's foot at once (its ropes gone for good, or the game saving him to leave).</summary>
        public void Down()
        {
            if (web != null)
                landing = carrier.InverseTransformPoint(KwRatLanding.Deck(web, me, stood));
            else if (stood != null)
                landing = stood.Value;
            else
                landing = transform.localPosition;
            Land();
        }

        // Off the climb, standing at the landing as every climb puts a player down.
        private void Land()
        {
            (Player player, Vector3 at) = (me, carrier.TransformPoint(landing));
            Free();
            if (!player.IsDead())
                KwClimbRoom.Place(player, at);
        }

        // Off the climb where he is, upright, his hands' items back, the fall made soft.
        private void Free()
        {
            if (Mine == this)
                Mine = null;
            if (me != null && me.m_attached && me.m_attachPoint == transform)
                me.AttachStop();
            if (me != null && !me.IsDead())
            {
                me.transform.rotation = Quaternion.Euler(0f, me.transform.eulerAngles.y, 0f);
                me.m_lastAttachBody = null;
                if (armed && !me.IsAttached())
                    me.ShowHandItems(false, false);
                KwSoftLanding.On(me);
            }
            Destroy(gameObject);
        }

        // What carried the climb is gone (a ship unloaded or sunk, a mast removed): the game lets him go; the fall made soft.
        private void OnDestroy()
        {
            if (Mine != this)
                return;
            Mine = null;
            if (me != null && me == Player.m_localPlayer && !me.IsDead())
                KwSoftLanding.On(me);
        }
    }
}
