using UnityEngine;

namespace Broadside
{
    /// <summary>
    /// What a decoration's aim met, as plain data (<see cref="KwDecoAim"/>): the point and the way its surface faces, the up
    /// and the heading of what it is part of (a launched ship's own, the world's on land), the middle of that ship, and for a
    /// railing its top's line and for a mast, a yard or a post the line down its middle and its radius.
    /// </summary>
    public struct KwDecoSurface
    {
        public Vector3 At, Normal, Up, Heading;

        /// <summary>Whether it is a launched ship's, and that ship's middle.</summary>
        public bool Ship;
        public Vector3 Middle;

        /// <summary>A railing's: the point on its top over the aim, and the way it runs; no way: not a railing.</summary>
        public Vector3 RailTop, RailWay;

        /// <summary>A round spar's: the point in its middle beside the aim, the way it runs, its radius; no way: not a spar.</summary>
        public Vector3 SparMiddle, SparWay;
        public float SparRadius;
    }

    /// <summary>
    /// Where a decoration goes on what is aimed at, plain vector arithmetic (no engine calls, so it is checked offline): its
    /// place, the way it faces and its up; null where it does not belong. On a deck it is square to the ship and upright on
    /// it however the ship lies, turning by the game's steps; on a railing it stands on the top's middle, facing inboard, a
    /// quarter turn a step; on a mast it is plumb, looking out of it in one of eight ways; on a wall it lies flat, or level
    /// where told; under a deck it hangs straight down.
    /// </summary>
    public static class KwDecoPose
    {
        /// <summary>The game's turn for one step of the wheel, degrees.</summary>
        public const float Step = 22.5f;

        // How far a surface may lean and still be a floor, a wall, a ceiling (the cosine of its way to up).
        private const float Floor = 0.6f, Wall = 0.6f, Ceiling = -0.5f;

        public static (Vector3 At, Vector3 Forward, Vector3 Up)? Of(KwDecoMount mount, KwDecoSurface s, int steps, bool level) => mount switch
        {
            KwDecoMount.Rail => OnRail(s, steps),
            KwDecoMount.Mast => OnMast(s, steps),
            KwDecoMount.Ceiling => Hung(s, steps),
            KwDecoMount.Wall => OnWall(s, level),
            KwDecoMount.Side => Outboard(s) ? OnWall(s, level) : null,
            _ => Standing(s, steps),
        };

        private static (Vector3, Vector3, Vector3)? Standing(KwDecoSurface s, int steps) =>
            Vector3.Dot(s.Normal, s.Up) < Floor ? null : (s.At, Turned(s.Heading, s.Up, steps * Step), s.Up);

        // A railing's top, or any top looking up (a post, a hatch's coaming, a fence).
        private static (Vector3, Vector3, Vector3)? OnRail(KwDecoSurface s, int steps)
        {
            if (s.RailWay == Vector3.zero)
                return Standing(s, steps);
            Vector3 along = s.RailWay.normalized, up = Flat(s.Up, along), across = Vector3.Cross(up, along);
            if (Vector3.Dot(across, s.Middle - s.RailTop) < 0f)
                across = -across;
            return (s.RailTop, Turned(across, up, steps * 90f), up);
        }

        // Round a spar the way nearest the aim of eight about the ship's heading, on its skin; on a flat post its face.
        private static (Vector3, Vector3, Vector3)? OnMast(KwDecoSurface s, int steps)
        {
            if (s.SparWay == Vector3.zero)
                return Mathf.Abs(Vector3.Dot(s.Normal, s.Up)) > 1f - Wall ? null : (s.At, Flat(s.Normal, s.Up), s.Up);
            Vector3 up = s.SparWay.normalized;
            if (Vector3.Dot(up, s.Up) < 0f)
                up = -up;
            if (Vector3.Dot(up, s.Up) < Floor)
                return null;
            Vector3 ahead = Flat(s.Heading, up), left = Vector3.Cross(up, ahead), aimed = Flat(s.Normal, up);
            float eighth = Mathf.Round(Mathf.Atan2(Vector3.Dot(aimed, left), Vector3.Dot(aimed, ahead)) * Mathf.Rad2Deg / 45f) * 45f;
            Vector3 way = Turned(ahead, up, eighth + steps * 45f);
            return (s.SparMiddle + way * s.SparRadius, way, up);
        }

        private static (Vector3, Vector3, Vector3)? Hung(KwDecoSurface s, int steps)
        {
            Vector3 forward = Turned(s.Heading, s.Up, steps * Step);
            if (s.SparWay != Vector3.zero)
                return Mathf.Abs(Vector3.Dot(s.SparWay.normalized, s.Up)) > Wall ? null : (s.SparMiddle - s.Up * s.SparRadius, forward, s.Up);
            return Vector3.Dot(s.Normal, s.Up) > Ceiling ? null : (s.At, forward, s.Up);
        }

        private static (Vector3, Vector3, Vector3)? OnWall(KwDecoSurface s, bool level)
        {
            if (Mathf.Abs(Vector3.Dot(s.Normal, s.Up)) > Wall)
                return null;
            return level ? (s.At, Flat(s.Normal, s.Up), s.Up) : (s.At, s.Normal.normalized, Flat(s.Up, s.Normal));
        }

        // A ship's outside looks away from its middle; on land any wall is one.
        private static bool Outboard(KwDecoSurface s)
        {
            if (!s.Ship)
                return true;
            Vector3 ahead = Flat(s.Heading, s.Up), from = s.At - s.Middle, side = from - s.Up * Vector3.Dot(from, s.Up);
            // the ship is long: its side is told by how far abeam a point is, its ends only past most of its length
            Vector3 way = side - ahead * (Vector3.Dot(side, ahead) * 0.8f);
            return Vector3.Dot(s.Normal, way) > 0f;
        }

        /// <summary>A way turned about an axis square to it, degrees, as Unity turns (clockwise seen from the axis's tip: left-handed).</summary>
        public static Vector3 Turned(Vector3 way, Vector3 axis, float degrees)
        {
            Vector3 flat = Flat(way, axis), side = Vector3.Cross(axis.normalized, flat);
            float a = degrees * Mathf.Deg2Rad;
            return flat * Mathf.Cos(a) + side * Mathf.Sin(a);
        }

        /// <summary>A way laid flat on the plane square to an axis, unit long; any such way when it runs along the axis.</summary>
        public static Vector3 Flat(Vector3 way, Vector3 axis)
        {
            axis = axis.normalized;
            Vector3 flat = way - axis * Vector3.Dot(way, axis);
            if (flat.sqrMagnitude < 1e-8f)
                flat = Vector3.Cross(axis, Mathf.Abs(axis.x) < 0.9f ? new Vector3(1f, 0f, 0f) : new Vector3(0f, 0f, 1f));
            return flat.normalized;
        }
    }
}
