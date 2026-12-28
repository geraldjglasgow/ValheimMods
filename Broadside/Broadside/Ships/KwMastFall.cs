using System.Collections.Generic;
using UnityEngine;

namespace Broadside
{
    /// <summary>
    /// A rig piece shot down (the user, 2026-10-26: "the ropes attaching the sail make a noise and split completely, and the
    /// sail falls over and then just disappears, for now"; then "it needs to take a lot longer to fall over, as it normally
    /// would: three to four and a half seconds, with the ropes snapping at different times, a little out of order"), on
    /// every screen that sees its fall mark come (<see cref="KwRigDamage"/>), never for one already down when the ship loads:
    /// the wood cracks at the break and what is past it (its look's high part, <see cref="KwRigLook.High"/>, and what of its
    /// fitting goes with it, <see cref="KwMastFallSplit"/>: a mast's pennant and the sails hung from above the break, a
    /// bowsprit's jibs; the sails below stay) begins to go, slowly at first and faster as it goes, about the break, a mast or
    /// cap away from the shot, a bowsprit down, over <see cref="Shortest"/> to <see cref="Longest"/> s (doubled from 3 to 4.5
    /// s, the user, 2026-10-27). Each rope tied on above the break
    /// stays fast at its far end, drawn taut as the piece leans and carries its head along, until its own moment in the first
    /// part of the fall (in no order; the ratlines with the first of their side's shrouds), when it snaps with the game's own sound (<see cref="KwRigSound"/>) and whips for <see cref="Whip"/> s before
    /// it is gone (<see cref="KwFallRope"/>). The length and the snaps' moments come from the fall mark, so every screen sees
    /// the same fall. As it goes its wood creaks and splinters, more as it leans (<see cref="KwMastCreak"/>); at the end it
    /// lands with a crash of timber and is hidden. Only drawn; nothing is sent.
    /// </summary>
    public sealed class KwMastFall : MonoBehaviour
    {
        public const float Shortest = 6f, Longest = 9f, Whip = 0.35f, SnapsWithin = 0.6f;
        private readonly List<(Transform Part, Vector3 At, Quaternion Turn)> parts = new List<(Transform, Vector3, Quaternion)>();
        private readonly List<KwFallRope> ropes = new List<KwFallRope>();
        private KwRigLook look = null!;
        private Vector3 pivot, axis, top;
        private float most, time, falling;
        private KwRigMark mark;
        private KwMastCreak? creak;

        /// <summary>A piece's fall begun, from its fall mark (where it broke, the heading it falls to).</summary>
        public static void Begin(KwRigLook look, KwRigMark fall)
        {
            Stop(look);
            KwMastFall made = look.gameObject.AddComponent<KwMastFall>();
            (made.look, made.mark) = (look, fall);
            made.Aim(look.Piece, fall);
            made.falling = Mathf.Lerp(Shortest, Longest, Chance(fall, 0));
            made.creak = new KwMastCreak(fall, made.falling);
            made.parts.Add((look.High, Vector3.zero, Quaternion.identity));
            Transform? goes = KwMastFallSplit.Gather(look, fall);
            if (goes != null)
                made.parts.Add((goes, look.Piece.Piece.Position, look.Piece.Piece.Rotation));
            made.Ropes(KwMastFallSplit.Ropes(look, fall), fall);
            made.Sounds();
        }

        // A share from 0 to 1, the same on every screen for this fall and this number (the fall's length, each rope's moment).
        internal static float Chance(KwRigMark fall, int i) =>
            Mathf.Repeat(Mathf.Sin(fall.A * 12.9898f + fall.B * 78.233f + i * 37.719f) * 43758.5453f, 1f);

        // About what it turns and how far: about the break, square to its spar and to where it falls.
        private void Aim(KwRigPiece piece, KwRigMark fall)
        {
            KwRigSpar main = piece.Main;
            pivot = piece.ToShip(main.At(Mathf.Clamp(fall.A, 0f, main.Length)));
            top = piece.ToShip(main.C);
            Vector3 along = piece.Piece.Rotation * KwMesh.ToUnity(main.Axis);
            float heading = fall.B * Mathf.Deg2Rad;
            Vector3 toward = piece.Kind == KwRigPiece.SpritKind ? Vector3.down : new Vector3(Mathf.Sin(heading), 0f, Mathf.Cos(heading));
            axis = Vector3.Cross(along, toward);
            if (axis.sqrMagnitude < 1e-4f)
                axis = Vector3.Cross(along, Vector3.forward);
            axis.Normalize();
            most = piece.Kind == KwRigPiece.SpritKind ? 60f : 95f;
        }

        // Each rope that parts with the fall (KwMastFallSplit.Ropes), held at its far end until it parts: one on the fitting
        // that stands led by its head; ratlines never outlast the first of their shrouds to part.
        private void Ropes(List<LineRenderer> lines, KwRigMark fall)
        {
            Transform ship = look.transform.parent;
            Transform? stands = look.Fitting;
            Dictionary<LineRenderer, KwFallShares> led = KwFallShares.Of(lines.FindAll(l => stands != null && l.transform.IsChildOf(stands)), ship, pivot.y);
            foreach (LineRenderer line in lines)
            {
                float at = Chance(fall, ropes.Count + 1) * SnapsWithin * falling;
                ropes.Add(new KwFallRope(line, ship, at, led.TryGetValue(line, out KwFallShares shares) ? shares : null));
            }
            foreach (KwFallRope rope in ropes)
            {
                if (KwFallShares.Under(rope.Name) is string shroud)
                    ropes.FindAll(r => r.Name.StartsWith(shroud, System.StringComparison.Ordinal)).ForEach(r => rope.SnapAt = Mathf.Min(rope.SnapAt, r.SnapAt));
            }
        }

        // The wood cracking at the break, the piece beginning to go (each rope snaps at its own moment).
        private void Sounds()
        {
            Transform ship = look.transform.parent;
            KwRigSound.Play(KwRigSound.Crack, ship.TransformPoint(pivot));
        }

        private void Update()
        {
            time += Time.deltaTime;
            creak?.Tick(time, look.transform.parent.TransformPoint(pivot));
            float angle = most * Mathf.Pow(Mathf.Clamp01(time / falling), 2.4f);
            Quaternion turn = Quaternion.AngleAxis(angle, axis);
            foreach (KwFallRope rope in ropes)
                rope.Show(time, look.transform.parent, new KwFallTurn(pivot, turn));
            foreach ((Transform part, Vector3 at, Quaternion rest) in parts)
            {
                if (part != null)
                    part.SetLocalPositionAndRotation(pivot + turn * (at - pivot), turn * rest);
            }
            if (time < falling)
                return;
            KwRigSound.Play(KwRigSound.Land, look.transform.parent.TransformPoint(pivot + turn * (top - pivot)), 0.8f, 0.9f);
            Gone(look, mark);
            Destroy(this);
        }

        /// <summary>A piece's falling stopped where it is (put back, or another fall begun).</summary>
        public static void Stop(KwRigLook look)
        {
            KwMastFall? falling = look.GetComponent<KwMastFall>();
            if (falling == null)
                return;
            foreach (KwFallRope rope in falling.ropes)
                rope.Restore();
            DestroyImmediate(falling);
        }

        /// <summary>
        /// A piece shown down after a fall (its high part and what went with it hidden, the ropes tied on above the break
        /// gone) or standing, fall null (everything back in its place, its ropes drawn).
        /// </summary>
        public static void Gone(KwRigLook look, KwRigMark? fall)
        {
            look.High.SetLocalPositionAndRotation(Vector3.zero, Quaternion.identity);
            look.High.gameObject.SetActive(fall == null);
            if (look.Fitting == null)
                return;
            look.Fitting.SetLocalPositionAndRotation(look.Piece.Piece.Position, look.Piece.Piece.Rotation);
            look.Fitting.gameObject.SetActive(true);
            if (fall == null)
            {
                KwMastFallSplit.Scatter(look);
                foreach (LineRenderer line in look.Fitting.GetComponentsInChildren<LineRenderer>(true))
                    line.enabled = true;
                KwRopeMesh.Bound(look.Fitting);
                return;
            }
            Transform? goes = KwMastFallSplit.Gather(look, fall.Value);
            goes?.SetLocalPositionAndRotation(look.Piece.Piece.Position, look.Piece.Piece.Rotation);
            goes?.gameObject.SetActive(false);
            foreach (LineRenderer line in KwMastFallSplit.Ropes(look, fall.Value))
                line.enabled = false;
        }
    }
}
