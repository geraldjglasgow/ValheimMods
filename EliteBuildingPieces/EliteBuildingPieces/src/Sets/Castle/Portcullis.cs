using System.Collections.Generic;
using HarmonyLib;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Castle
{
    /// <summary>
    /// Hauls a portcullis' grate up and lets it drop, following the state the game's Door gives it: 0 down, anything else
    /// up. The Door does the rest (the use key, the ward check, the state in the ZDO, set by the ZDO's owner). Its SetState
    /// runs on every peer that has the gate loaded, a server that owns the area included, so the bands and their colliders
    /// stand in the same place for everyone; a gate that loads raised is raised at once. Switched off while the grate is
    /// still. The bands and how far each rises: <see cref="CastleGate.Bands"/>.
    /// </summary>
    public sealed class Portcullis : MonoBehaviour
    {
        // Metres a second hauled up, metres a second squared let go: 4 s up, two thirds of a second down.
        private const float Haul = 0.72f, Drop = 13f;
        private const string HaulSound = "sfx_morkhalla_gate_open_start", LandSound = "sfx_morkhalla_gate_open_end";

        private static readonly List<Portcullis> standing = new List<Portcullis>();

        private readonly List<GateWinch> winches = new List<GateWinch>();
        private readonly Transform[] bands = new Transform[CastleGate.Bands.Length];
        private float speed;
        private bool shown;

        /// <summary>The game's door on this gate.</summary>
        public Door Door { get; private set; }

        /// <summary>How far the grate is up now, in metres.</summary>
        public float Lift { get; private set; }

        /// <summary>Whether it is up or on its way up.</summary>
        public bool Raised { get; private set; }

        /// <summary>What its grate is made of, for the winches; null where nothing is drawn.</summary>
        private Material Metal => bands[0] != null && bands[0].GetComponentInChildren<MeshRenderer>(true) is MeshRenderer grate ? grate.sharedMaterial : null;

        /// <summary>Makes a gate prefab a portcullis. Its stone does not rot in the rain as the iron gate does.</summary>
        public static void Fit(GameObject gate)
        {
            gate.GetComponent<WearNTear>().m_noRoofWear = false;
            gate.AddComponent<Portcullis>();
        }

        /// <summary>The nearest one within reach of a point; null when there is none.</summary>
        public static Portcullis Nearest(Vector3 from, float reach)
        {
            Portcullis nearest = null;
            float best = reach * reach;
            foreach (Portcullis gate in standing)
            {
                float far = (gate.transform.position - from).sqrMagnitude;
                if (far <= best)
                    (nearest, best) = (gate, far);
            }
            return nearest;
        }

        private void Awake()
        {
            enabled = false;
            Door = GetComponent<Door>();
            for (int i = 0; i < bands.Length; i++)
                bands[i] = transform.Find(CastleGate.Bands[i].Name);
            // Not the ghost in a builder's hands: it has no ZDO.
            if (TryGetComponent(out ZNetView view) && view.GetZDO() != null)
                standing.Add(this);
        }

        private void OnDestroy() => standing.Remove(this);

        /// <summary>The door's state, told whenever anything in the gate's ZDO changes.</summary>
        public void Follow(bool raised)
        {
            if (shown && raised == Raised)
                return;
            Raised = raised;
            GateWinch.On(this, winches);
            foreach (GateWinch winch in winches)
                winch.Match(Metal);
            enabled = shown;
            if (!shown)
                Show(raised ? CastleGate.Lift : 0f);
            else if (raised)
                CastleSound.Play(HaulSound, transform.position);
            (shown, speed) = (true, 0f);
        }

        /// <summary>A winch that came after the gate joins in, and shows how far the grate is up.</summary>
        public void Meet(GateWinch winch)
        {
            if (!winches.Contains(winch))
                winches.Add(winch);
            winch.Match(Metal);
            winch.Turn(Lift);
        }

        private void Update()
        {
            if (Raised)
            {
                Show(Mathf.Min(CastleGate.Lift, Lift + Haul * Time.deltaTime));
                enabled = Lift < CastleGate.Lift;
                return;
            }
            speed += Drop * Time.deltaTime;
            Show(Mathf.Max(0f, Lift - speed * Time.deltaTime));
            enabled = Lift > 0f;
            if (!enabled)
                CastleSound.Play(LandSound, transform.position);
        }

        private void Show(float lift)
        {
            Lift = lift;
            for (int i = 0; i < bands.Length; i++)
            {
                if (bands[i] != null)
                    bands[i].localPosition = new Vector3(0f, CastleGate.Bands[i].Bottom + Mathf.Min(lift, CastleGate.Bands[i].Rise), 0f);
            }
            foreach (GateWinch winch in winches)
            {
                if (winch != null)
                    winch.Turn(lift);
            }
        }
    }

    /// <summary>Hands each state the game's Door shows to the door's <see cref="Portcullis"/>, if it is one.</summary>
    [HarmonyPatch(typeof(Door), nameof(Door.SetState))]
    public static class PortcullisPatch
    {
        [HarmonyPostfix]
        private static void Postfix(Door __instance, int state)
        {
            if (__instance.TryGetComponent(out Portcullis gate))
                gate.Follow(state != 0);
        }
    }
}
