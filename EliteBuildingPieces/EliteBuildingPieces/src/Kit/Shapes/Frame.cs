using UnityEngine;

namespace EliteBuildingPieces.Kit
{
    /// <summary>
    /// A place and a turn: an origin and three square axes, in Unity's axes (x right, y up, z forward) and its turning
    /// sense (a positive turn is the one Quaternion.Euler makes). Written in plain arithmetic, without Unity's native
    /// calls (Quaternion.Euler, Matrix4x4.TRS), so the shape code also runs outside the game, in the offline preview.
    /// Every step is in the frame's own axes: <c>Frame.At(0, 1, 0).TurnY(90).Move(0, 0, 0.5f)</c>.
    /// </summary>
    public readonly struct Frame
    {
        public Frame(Vector3 origin, Vector3 x, Vector3 y, Vector3 z)
        {
            (Origin, X, Y, Z) = (origin, x, y, z);
        }

        public Vector3 Origin { get; }
        public Vector3 X { get; }
        public Vector3 Y { get; }
        public Vector3 Z { get; }

        public static Frame Identity => At(0f, 0f, 0f);

        public static Frame At(float x, float y, float z) => At(new Vector3(x, y, z));

        public static Frame At(Vector3 origin) =>
            new Frame(origin, new Vector3(1f, 0f, 0f), new Vector3(0f, 1f, 0f), new Vector3(0f, 0f, 1f));

        /// <summary>At the middle between two points, y along from a to b (a beam or a log between them), z as near side as it goes.</summary>
        public static Frame Between(Vector3 a, Vector3 b, Vector3 side)
        {
            Vector3 y = (b - a).normalized;
            Vector3 x = Vector3.Cross(y, side).normalized;
            if (x.sqrMagnitude < 0.5f)
                x = Vector3.Cross(y, Mathf.Abs(y.y) < 0.9f ? new Vector3(0f, 1f, 0f) : new Vector3(1f, 0f, 0f)).normalized;
            return new Frame((a + b) * 0.5f, x, y, Vector3.Cross(x, y));
        }

        public Frame Move(float x, float y, float z) => new Frame(Point(new Vector3(x, y, z)), X, Y, Z);

        public Frame TurnX(float degrees)
        {
            (float c, float s) = Turn(degrees);
            return new Frame(Origin, X, Y * c + Z * s, Z * c - Y * s);
        }

        public Frame TurnY(float degrees)
        {
            (float c, float s) = Turn(degrees);
            return new Frame(Origin, X * c - Z * s, Y, X * s + Z * c);
        }

        public Frame TurnZ(float degrees)
        {
            (float c, float s) = Turn(degrees);
            return new Frame(Origin, X * c + Y * s, Y * c - X * s, Z);
        }

        /// <summary>A point given in this frame, in the frame's parent.</summary>
        public Vector3 Point(Vector3 local) => Origin + Way(local);

        /// <summary>A direction given in this frame, in the frame's parent.</summary>
        public Vector3 Way(Vector3 local) => X * local.x + Y * local.y + Z * local.z;

        /// <summary>This frame, given in the parent's own frame, in the parent's parent.</summary>
        public Frame In(Frame parent) => new Frame(parent.Point(Origin), parent.Way(X), parent.Way(Y), parent.Way(Z));

        /// <summary>The turn as Unity's own (native: only in the game).</summary>
        public Quaternion Rotation => Quaternion.LookRotation(Z, Y);

        private static (float Cos, float Sin) Turn(float degrees)
        {
            float a = degrees * Mathf.Deg2Rad;
            return (Mathf.Cos(a), Mathf.Sin(a));
        }
    }
}
