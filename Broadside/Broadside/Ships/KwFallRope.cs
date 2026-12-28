using System;
using System.Collections.Generic;
using UnityEngine;

namespace Broadside
{
    /// <summary>How far a falling rig piece has turned about its break (<see cref="KwMastFall"/>), in the ship's frame.</summary>
    internal readonly struct KwFallTurn
    {
        private readonly Vector3 pivot;
        private readonly Quaternion turn;

        public KwFallTurn(Vector3 pivot, Quaternion turn) => (this.pivot, this.turn) = (pivot, turn);

        /// <summary>Where a point of the piece is now.</summary>
        public Vector3 Of(Vector3 rest) => pivot + turn * (rest - pivot);
    }

    /// <summary>
    /// One rope of a falling rig piece (<see cref="KwMastFall"/>), held until its moment, then it snaps with its sound, whips
    /// and is gone; its points are put back as they were for when the piece is put back. A rope that goes with a falling
    /// sail stays fast at its far end (where it was tied, kept in the ship's frame), the rest of it drawn along. One of the
    /// mast's fixed ropes, whose lines stay where they were (<see cref="KwFallShares"/>), is led by its head, which leans
    /// with the mast while its foot stays on the ship; the ratlines go up their shrouds with them.
    /// </summary>
    internal sealed class KwFallRope
    {
        private readonly LineRenderer line;
        private readonly Vector3[] points, shown;
        private readonly Vector3 across, pin;
        private readonly KwFallShares? shares;
        private bool snapped, gone;

        public KwFallRope(LineRenderer line, Transform ship, float snapAt, KwFallShares? shares)
        {
            (this.line, this.shares, SnapAt) = (line, shares, snapAt);
            points = new Vector3[line.positionCount];
            line.GetPositions(points);
            shown = (Vector3[])points.Clone();
            Vector3 run = points[points.Length - 1] - points[0], side = Vector3.Cross(run, Vector3.up);
            across = side.sqrMagnitude > 1e-6f ? side.normalized : Vector3.right;
            pin = ship.InverseTransformPoint(line.transform.TransformPoint(points[points.Length - 1]));
        }

        public string Name => line.name;

        /// <summary>When it snaps, in seconds of the fall.</summary>
        public float SnapAt { get; set; }

        /// <summary>The rope at this moment of the fall: held, whipping, or gone.</summary>
        public void Show(float time, Transform ship, KwFallTurn turn)
        {
            if (gone || line == null)
                return;
            if (time < SnapAt)
                Hold(ship, turn);
            else if (time < SnapAt + KwMastFall.Whip)
                Lash(time - SnapAt);
            else
                Part();
        }

        // Led by its head, or its far end kept where it was tied and the rest of it moved along in proportion, so it reads as
        // drawn taut.
        private void Hold(Transform ship, KwFallTurn turn)
        {
            if (shares != null)
            {
                for (int k = 0; k < points.Length; k++)
                    shown[k] = line.transform.InverseTransformPoint(ship.TransformPoint(shares.At(k, turn)));
                line.SetPositions(shown);
                return;
            }
            Vector3 end = line.transform.InverseTransformPoint(ship.TransformPoint(pin)), shift = end - points[points.Length - 1];
            for (int k = 0; k < points.Length; k++)
                shown[k] = points[k] + shift * (k / (points.Length - 1f));
            line.SetPositions(shown);
        }

        // Parted: its snap heard once where it broke, then a fading lash across its run, from where it was held.
        private void Lash(float since)
        {
            if (!snapped)
            {
                snapped = true;
                KwRigSound.Play(KwRigSound.Snap, line.transform.TransformPoint(points[points.Length - 1]));
                (shares != null ? shown : points).CopyTo(held = new Vector3[points.Length], 0);
            }
            float fade = 1f - since / KwMastFall.Whip, swing = 0.3f * Mathf.Sin(since * 2f * Mathf.PI * 5f) * Mathf.Max(0f, fade);
            for (int k = 0; k < points.Length; k++)
                shown[k] = held[k] + across * (swing * Mathf.Sin(Mathf.PI * k / (points.Length - 1f)));
            line.SetPositions(shown);
        }

        private Vector3[] held = new Vector3[0];

        private void Part()
        {
            gone = true;
            line.SetPositions(points);
            line.enabled = false;
        }

        /// <summary>Its points put back as they were drawn.</summary>
        public void Restore()
        {
            if (line != null)
                line.SetPositions(points);
        }
    }

    /// <summary>
    /// How much of one of a mast's fixed ropes goes with its falling head (<see cref="KwFallRope"/>), from where its points were
    /// (the ship's frame): a rope to the ship, all of it at its head and none at its foot, so it stays straight; the
    /// ratlines by their height up their shrouds; a rope on the mast itself (a halyard down it, a topping lift, a shroud down
    /// to a platform) as a part of it, above where it broke. Plain arithmetic.
    /// </summary>
    internal sealed class KwFallShares
    {
        private static readonly string[] OnMast = { "halyard", "lift", KwShroudFan.Upper };

        private readonly Vector3[] rest;
        private readonly float[] share;
        private readonly Vector3 head;
        private readonly bool whole;

        /// <summary>A rope's shares; web, for the ratlines, one of their side's shrouds (its head and its foot).</summary>
        public KwFallShares(string name, Vector3[] rest, float breaks, (Vector3 Head, Vector3 Foot)? web)
        {
            (this.rest, share, head) = (rest, new float[rest.Length], web?.Head ?? rest[0]);
            Vector3 foot = web?.Foot ?? rest[rest.Length - 1];
            whole = Array.Exists(OnMast, n => name.StartsWith(n, StringComparison.Ordinal)) && (foot.y > breaks || !name.StartsWith(KwShroudFan.Upper, StringComparison.Ordinal));
            for (int k = 0; k < rest.Length; k++)
                share[k] = whole ? (rest[k].y > breaks ? 1f : 0f) : web != null ? Mathf.InverseLerp(foot.y, head.y, rest[k].y) : 1f - k / (rest.Length - 1f);
        }

        /// <summary>A point of the rope with its mast turned so far.</summary>
        public Vector3 At(int k, KwFallTurn turn) => rest[k] + (whole ? turn.Of(rest[k]) - rest[k] : turn.Of(head) - head) * share[k];

        /// <summary>A line's points in the ship's frame.</summary>
        public static Vector3[] Rest(LineRenderer line, Transform ship)
        {
            Vector3[] points = new Vector3[line.positionCount];
            line.GetPositions(points);
            return Array.ConvertAll(points, p => ship.InverseTransformPoint(line.transform.TransformPoint(p)));
        }

        /// <summary>
        /// A falling mast's fixed ropes' shares, by line (none for a rope that goes with a sail), each line's points read once.
        /// </summary>
        public static Dictionary<LineRenderer, KwFallShares> Of(List<LineRenderer> lines, Transform ship, float breaks)
        {
            Dictionary<LineRenderer, KwFallShares> shares = new Dictionary<LineRenderer, KwFallShares>();
            foreach (LineRenderer line in lines)
                shares[line] = new KwFallShares(line.name, Rest(line, ship), breaks, Shroud(lines, line.name, ship));
            return shares;
        }

        // One of the shrouds a side's ratlines are on; null for any other rope.
        private static (Vector3 Head, Vector3 Foot)? Shroud(List<LineRenderer> lines, string name, Transform ship)
        {
            string? shroud = Under(name);
            LineRenderer? line = shroud == null ? null : lines.Find(l => l.name.StartsWith(shroud, StringComparison.Ordinal));
            if (line == null)
                return null;
            Vector3[] rest = Rest(line, ship);
            return (rest[0], rest[rest.Length - 1]);
        }

        /// <summary>The names of the shrouds a side's ratlines are on begin with this; null for any other rope.</summary>
        public static string? Under(string name) =>
            name.StartsWith(KwShroudFan.Rungs, StringComparison.Ordinal) ? KwShroudFan.Shroud + name.Substring(KwShroudFan.Rungs.Length) : null;
    }
}
