using LocalEffects;
using UnityEngine;

namespace Broadside
{
    /// <summary>
    /// A rowing bench's oar and its rower drawn, on a screen only, from what every peer has: the ship's call
    /// (<see cref="KwOarCrew.CallOf"/>), whether a rower sits there and is spent, and the network clock, so every oar on every
    /// screen keeps one stroke (<see cref="KwOarStroke"/>). At rest, unmanned or spent the oar is held up out of the
    /// water; it eases into the stroke and out of it. After the animator the rower's fists go onto the loom and his back
    /// goes with the pull (<see cref="KwHelmPose"/>, the helmsman's, the LimbIk library). Far from the camera it is left as
    /// it lies.
    /// </summary>
    public sealed class KwOarLook
    {
        private const float Near = 60f, Ease = 1.6f, HandsEase = 4f, LookEvery = 0.25f, Heard = 25f;

        private readonly Transform oar, shaft, rowlock;
        private KwHelmPose? pose;
        private Player? rower;
        private float weight, hands, lean, looked, last;
        private bool seen;

        public KwOarLook(KwOar piece)
        {
            oar = piece.transform.Find(KwOars.Oar);
            shaft = oar.Find(KwOars.Shaft);
            rowlock = piece.transform.Find(KwOars.Rowlock);
        }

        /// <summary>
        /// The rowlock on the ship's side and the oar's length, as the bench is laid; the oar held up. False with no ship to lay
        /// it to: a bench left in the scene a moment after its ship was unloaded, laid once it is aboard again.
        /// </summary>
        public bool Lay(KwOar piece)
        {
            KwShipRiders? ship = piece.Aboard.On != null ? piece.Aboard.On : KwShipRiderAim.Ship;
            if (ship == null)
                return false;
            KwOarLay lay = piece.Lay!.Value;
            // a point of the ship's frame in the bench's (which stands square on the ship)
            Vector3 at = piece.transform.InverseTransformPoint(ship.transform.TransformPoint(lay.Rowlock));
            (rowlock.localPosition, oar.localPosition) = (at, at);
            // the oar's mesh runs along its own +z: the outboard part stretched to its length
            shaft.localScale = new Vector3(1f, 1f, lay.Length / KwOars.Drawn);
            Turn(lay, 0f, KwOarStroke.Rest);
            return true;
        }

        private void Turn(in KwOarLay lay, float sweep, float lift) => oar.localRotation = Quaternion.LookRotation(lay.Way(sweep, lift), Vector3.up);

        /// <summary>Each frame: who rows (a few times a second), and the oar in the stroke or held up.</summary>
        public void Draw(KwOar piece, float dt)
        {
            if (!piece.Lay.HasValue)
                return;
            if (Time.time >= looked)
                Look(piece);
            if (!seen)
                return;
            KwOarCall call = rower != null && !piece.Tired ? KwOarCrew.CallOf(piece.Aboard.On) : KwOarCall.Rest;
            float aim = call == KwOarCall.Rest ? 0f : 1f;
            if (weight == 0f && aim == 0f && last < 0f)
                return;
            weight = Mathf.MoveTowards(weight, aim, Ease * dt);
            double now = ZNet.instance != null ? ZNet.instance.GetTimeSeconds() : Time.time;
            float phase = KwOarStroke.Phase(now, call == KwOarCall.Astern);
            (float sweep, float lift, float leaning) = KwOarStroke.At(phase);
            lean = leaning * weight;
            Turn(piece.Lay.Value, sweep * weight, Mathf.Lerp(KwOarStroke.Rest, lift, weight));
            Splash(piece, phase);
            last = weight == 0f ? -1f : phase;
        }

        private void Look(KwOar piece)
        {
            looked = Time.time + LookEvery;
            Camera? eye = Utils.GetMainCamera();
            bool was = seen;
            seen = eye != null && (eye.transform.position - piece.transform.position).sqrMagnitude < Near * Near && (was || Lay(piece));
            if (seen && !was)
                last = 0f;
            Player? now = piece.Rower;
            if (now != null && now != rower)
                (pose, hands) = (KwHelmPose.Of(now), 0f);
            rower = now;
        }

        // The blade going in, heard near by.
        private void Splash(KwOar piece, float phase)
        {
            bool catching = last > KwOarStroke.Drive && phase < KwOarStroke.Drive;
            Camera? eye = catching && weight > 0.8f ? Utils.GetMainCamera() : null;
            if (eye == null || ZNetScene.instance == null)
                return;
            Vector3 blade = oar.position + oar.forward * piece.Lay!.Value.Length;
            if ((eye.transform.position - blade).sqrMagnitude < Heard * Heard)
                LocalEffect.SoundOnly(ZNetScene.instance.GetPrefab("sfx_footstep_swim"), blade, 0.6f);
        }

        /// <summary>After the animator: the rower's fists on the loom and his back with the pull; let go once he is up.</summary>
        public void Hands(KwOar piece, float dt)
        {
            if (pose == null || !seen || !piece.Lay.HasValue)
                return;
            if (pose.Player == null)
            {
                pose = null;
                return;
            }
            hands = Mathf.MoveTowards(hands, rower == pose.Player ? 1f : 0f, HandsEase * dt);
            if (hands <= 0f && rower == null)
            {
                pose = null;
                return;
            }
            Vector3 outer = oar.position - oar.forward * (KwOars.Grip - KwOars.Fists), inner = oar.position - oar.forward * (KwOars.Grip + KwOars.Fists);
            // facing aft, port is on his right
            bool port = piece.Lay.Value.Side < 0f;
            pose.Pose(new KwHelmHold(port ? inner : outer, port ? outer : inner, lean, 0f), hands);
        }
    }
}
