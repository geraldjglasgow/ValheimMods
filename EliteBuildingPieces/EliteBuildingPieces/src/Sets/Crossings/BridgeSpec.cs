using System.Globalization;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Crossings
{
    /// <summary>
    /// One hung bridge as plain numbers, saved as text in the bridge's ZDO (<see cref="Key"/>:
    /// <c>1|run|rise|turnA|turnB|seed</c>) so every peer builds the same planks, ropes and colliders: the level distance and
    /// the climb from post A to post B, how far each post is turned from square to the bridge (degrees), and a seed for its
    /// uneven planks. The bridge's own frame stands at the middle between the two posts' feet, z from A to B, level. The
    /// posts are found again by their places, never by their ids: the game gives every object a new id when a world loads.
    /// </summary>
    public sealed class BridgeSpec
    {
        public const string Key = "ebp_bridge";

        /// <summary>The bridge's direction beside it, in degrees, exact.</summary>
        public const string YawKey = "ebp_bridge_yaw";
        private const string Head = "1";

        // Players slide down anything steeper than 38 degrees: a steep bridge is pulled tighter to stay under it at its ends.
        private const float Slack = 0.045f, SteepestWalk = 0.72f;
        private static readonly CultureInfo Inv = CultureInfo.InvariantCulture;
        private readonly float sag, square;

        public BridgeSpec(float run, float rise, float turnA, float turnB, int seed)
        {
            (Run, Rise, TurnA, TurnB, Seed) = (run, rise, turnA, turnB, seed);
            Length = Mathf.Sqrt(run * run + rise * rise);
            square = Mathf.Cos(Mathf.Max(Mathf.Abs(turnA), Mathf.Abs(turnB)) * Mathf.Deg2Rad);
            sag = run * Mathf.Clamp((SteepestWalk * square - Mathf.Abs(rise) / run) / 4f, 0f, Slack);
        }

        public float Run { get; }
        public float Rise { get; }
        public float TurnA { get; }
        public float TurnB { get; }
        public int Seed { get; }

        /// <summary>From post to post, straight; what the bridge is paid by.</summary>
        public float Length { get; }

        /// <summary>
        /// How steep it is to walk, in degrees, before it sags: more than its climb when a post is turned, as its planks then
        /// lie askew on the slope.
        /// </summary>
        public float Steep => Mathf.Atan2(Mathf.Abs(Rise), Run * square) * Mathf.Rad2Deg;

        /// <summary>The feet of the two posts in the bridge's frame.</summary>
        public Vector3 A => new Vector3(0f, Rise * -0.5f, Run * -0.5f);
        public Vector3 B => new Vector3(0f, Rise * 0.5f, Run * 0.5f);

        /// <summary>
        /// A point of the hanging bridge: so far along it (0 at post A, 1 at post B), so far to its right and over its line
        /// at the posts (metres; to the side less in the middle of a bridge between turned posts).
        /// </summary>
        public Vector3 At(float along, float side, float up)
        {
            Vector3 a = A + Side(TurnA) * side, b = B + Side(TurnB) * side;
            Vector3 p = a + (b - a) * along;
            p.y += up - 4f * sag * along * (1f - along);
            return p;
        }

        /// <summary>The bridge's own frame there: x across it, y up from it, z along it.</summary>
        public Kit.Frame FrameAt(float along)
        {
            Vector3 x = (At(along, 1f, 0f) - At(along, -1f, 0f)).normalized;
            Vector3 way = (At(along + 0.01f, 0f, 0f) - At(along - 0.01f, 0f, 0f)).normalized;
            Vector3 y = Vector3.Cross(way, x).normalized;
            return new Kit.Frame(At(along, 0f, 0f), x, y, Vector3.Cross(x, y));
        }

        /// <summary>How wide it is there, as a share of its width at a post square to it.</summary>
        public float Width(float along) => Vector3.Distance(At(along, 0.5f, 0f), At(along, -0.5f, 0f));

        private static Vector3 Side(float turn) => new Vector3(Mathf.Cos(turn * Mathf.Deg2Rad), 0f, -Mathf.Sin(turn * Mathf.Deg2Rad));

        public override string ToString() => string.Join("|", Head, Text(Run), Text(Rise), Text(TurnA), Text(TurnB), Seed.ToString(Inv));

        private static string Text(float value) => value.ToString("F3", Inv);

        /// <summary>A bridge from its saved text; false for anything else.</summary>
        public static bool TryParse(string text, out BridgeSpec spec)
        {
            spec = null;
            string[] parts = (text ?? "").Split('|');
            if (parts.Length != 6 || parts[0] != Head || !Number(parts[1], out float run) || !Number(parts[2], out float rise)
                || !Number(parts[3], out float turnA) || !Number(parts[4], out float turnB)
                || !int.TryParse(parts[5], NumberStyles.Integer, Inv, out int seed) || run < 1f || run > 100f || Mathf.Abs(rise) > 100f)
                return false;
            spec = new BridgeSpec(run, rise, turnA, turnB, seed);
            return true;
        }

        private static bool Number(string text, out float value) =>
            float.TryParse(text, NumberStyles.Float, Inv, out value) && !float.IsNaN(value) && !float.IsInfinity(value);
    }
}
