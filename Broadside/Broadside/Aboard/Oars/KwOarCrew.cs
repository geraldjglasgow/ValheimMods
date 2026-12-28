using System.Collections.Generic;
using PatchGuard;
using UnityEngine;

namespace Broadside
{
    /// <summary>
    /// A launched ship's oars together, on the ship's object (added by the first bench riding it, on every peer). The
    /// ship's owner decides what they do (<see cref="KwOarPower.Call"/>: with the helm's rowing, or under sails that hang
    /// empty), writes it to the ship's ZDO when it changes (<see cref="CallKey"/>, so every screen draws the same and each
    /// rower's game spends his stamina), and in each physics step, while the ship floats and is not at anchor, adds the
    /// oars at work to it: speed ahead or astern at the centre of weight, whichever sides they are on (a crew on one side
    /// holds her straight), and with the helm over a push at the stern that turns her, as the game's own rowing does.
    /// Nothing on the ship is changed: with nobody at the oars it goes as before.
    /// </summary>
    public sealed class KwOarCrew : MonoBehaviour
    {
        public const string CallKey = "bs_oars";
        private static readonly int CallHash = CallKey.GetStableHashCode();

        // How often the oars at work are counted; the call is kept at least this long.
        private const float CountEvery = 0.25f, Settle = 1.5f;

        private readonly List<KwOar> oars = new List<KwOar>();
        private Ship? ship;
        private KwShipHydro? hydro;
        private KwShipAnchor? anchor;
        private KwOarCall call;
        private float nextCount, settled;
        private int working;
        private bool broken;

        /// <summary>A bench riding this ship counted (the component added to the ship when it has none).</summary>
        public static void Add(KwShipRiders on, KwOar oar)
        {
            KwOarCrew crew = on.TryGetComponent(out KwOarCrew had) ? had : on.gameObject.AddComponent<KwOarCrew>();
            if (!crew.oars.Contains(oar))
                crew.oars.Add(oar);
        }

        /// <summary>A bench no longer counted on that ship.</summary>
        public static void Remove(KwShipRiders? on, KwOar oar)
        {
            if (on != null && on.TryGetComponent(out KwOarCrew crew))
                crew.oars.Remove(oar);
        }

        /// <summary>What a ship's oars are called to do, from its ZDO.</summary>
        public static KwOarCall CallOf(KwShipRiders? ship) => ship != null && ship.Zdo is ZDO zdo ? (KwOarCall)zdo.GetInt(CallHash) : KwOarCall.Rest;

        private void Awake() => (ship, hydro) = (GetComponent<Ship>(), GetComponent<KwShipHydro>());

        // A throw is reported once and stops these oars, rather than once a step.
        private void FixedUpdate()
        {
            if (broken || oars.Count == 0 || ship == null || ship.m_body == null || ship.m_nview == null || !ship.m_nview.IsValid() || !ship.m_nview.IsOwner())
                return;
            broken = true;
            Guard.Run("Broadside oars", static c => c.Step(Time.fixedDeltaTime), this);
            broken = false;
        }

        private void Step(float dt)
        {
            if (Time.time >= nextCount)
                Count();
            Decide(dt);
            if (working == 0 || call == KwOarCall.Rest || hydro == null || !hydro.Afloat)
                return;
            Rigidbody body = ship!.m_body;
            float way = call == KwOarCall.Astern ? -1f : 1f, helm = ship.m_rudderValue;
            float push = KwOarPower.Push(working, body.mass) * KwSettings.Speed * dt;
            Vector3 forward = ship.transform.forward, right = ship.transform.right;
            body.AddForce(forward * (way * push * (1f - 0.5f * Mathf.Abs(helm))), ForceMode.VelocityChange);
            body.AddForceAtPosition(right * (-helm * way * KwOarPower.Turn * push * body.mass), ship.transform.position + forward * ship.m_stearForceOffset, ForceMode.Impulse);
        }

        private void Count()
        {
            nextCount = Time.time + CountEvery;
            working = 0;
            foreach (KwOar oar in oars)
                working += oar != null && oar.Working ? 1 : 0;
        }

        // What they do now, written when it changes: at rest with nobody at the oars or the anchor down.
        private void Decide(float dt)
        {
            float sail = Vector3.Dot(ship!.m_sailForce, ship.transform.forward) / dt;
            KwOarCall now = working == 0 || Anchored() ? KwOarCall.Rest : KwOarPower.Call(ship.m_speed, sail, call);
            KwOarCall shown = (KwOarCall)ship.m_nview.GetZDO().GetInt(CallHash);
            bool sailing = ship.m_speed == Ship.Speed.Half || ship.m_speed == Ship.Speed.Full;
            if (now == call && shown == call || sailing && Time.time < settled)
                return;
            (call, settled) = (now, Time.time + Settle);
            ship.m_nview.GetZDO().Set(CallHash, (int)now);
        }

        private bool Anchored()
        {
            if (anchor == null && !TryGetComponent(out anchor))
                return false;
            return anchor!.Down;
        }
    }
}
