using System.Collections.Generic;
using System.Linq;
using EliteBuildingPieces.Kit;
using UnityEngine;

namespace EliteBuildingPieces.Sets.ShipRoofs
{
    /// <summary>
    /// The planking of a stretch of the hull (<see cref="HullForm"/>): seven strakes a side, each lapping over the one below it as
    /// roof boards do. (Laid as sailed and turned over, the laps would let the rain in.) A strake is a board bent along the
    /// ship and flat across it: outer face, the lip of its lower edge, inner face and the top edge one sees from inside.
    /// </summary>
    public sealed class Hull
    {
        // How far a strake's top reaches in behind the next one's foot, and how much of the step is left at the stem.
        private const float Behind = 0.07f, Faded = 0.3f;

        // Steps along the bow, and the outside of a split log across the board (share of its width, how far it stands out).
        private const float Step = 0.34f;
        private static readonly (float Across, float Out)[] flat = { (0f, 0f), (1f, 0f) };
        private static readonly (float Across, float Out)[] split = { (0f, -0.03f), (0.1f, 0.025f), (0.36f, 0.06f), (0.66f, 0.05f), (1f, 0f) };

        public Hull(Shape shape, HullWood wood, float start)
        {
            (Shape, Wood, Start) = (shape, wood, start);
        }

        public Shape Shape { get; }
        public HullWood Wood { get; }

        /// <summary>How far past the gable the piece's pivot lies.</summary>
        public float Start { get; }

        /// <summary>A point of the form's right side in the piece, on the side asked for (1 or -1).</summary>
        public Vector3 Place(Vector3 at, float side) => new Vector3(at.x * side, at.y, at.z - Start);

        /// <summary>All strakes from one place past the gable to another, or to the stem.</summary>
        public void Strakes(float from, float to)
        {
            foreach (float side in new[] { 1f, -1f })
            {
                for (int i = 0; i < HullForm.Strakes; i++)
                    Joined(i, side, from, to);
            }
        }

        /// <summary>
        /// One strake, over the hall now and then of two boards that meet on a rib (split logs always, their bark repeats): so
        /// the joints every 2 m, where one piece ends, are not the only ones.
        /// </summary>
        public void Joined(int strake, float side, float from, float to)
        {
            HullNails.Lay(this, strake, side, from, to);
            float rib = from + (Shape.Random.Next(2) == 0 ? 0.5f : 1.5f);
            if (to > 0f || (!Wood.Split && Shape.Random.Next(5) < 2))
            {
                Strake(strake, side, from, to);
                return;
            }
            Strake(strake, side, from, rib);
            Strake(strake, side, rib, to);
        }

        /// <summary>One strake on one side, both ends closed.</summary>
        public void Strake(int strake, float side, float from, float to)
        {
            List<Cut> cuts = Cuts(strake, side, from, to);
            (float Across, float Out)[] face = Wood.Split ? split : flat;
            Strip(cuts, Wood.Outside, 1f, face.Select(f => (System.Func<Cut, Vector3>)(c => Vector3.LerpUnclamped(c.LowOut, c.HighOut, f.Across) + c.Out * f.Out)).ToArray());
            Strip(cuts, Wood.Strake, -1f, c => c.LowIn, c => c.HighIn);
            Strip(cuts, Wood.Strake, 0f, c => c.LowIn, c => face.Length > 2 ? c.LowOut - c.Out * 0.03f : c.LowOut);
            Strip(cuts, Wood.Strake, 2f, c => c.HighIn, c => c.HighOut);
            Close(cuts[0], cuts[1], face, strake);
            Close(cuts[cuts.Count - 1], cuts[cuts.Count - 2], face, strake);
        }

        /// <summary>
        /// A place on a strake's outer face, this share of its width up from its foot: x along the ship, y out of the hull, z
        /// across the board.
        /// </summary>
        public Frame On(int strake, float side, float past, float share)
        {
            // Toward the stem a strake's two edges end at different places: across it is from share to share, as it is drawn.
            float along = Mathf.Max(0f, past - HullForm.Joint) / (HullForm.End(strake) - HullForm.Joint);
            float high = past <= HullForm.Joint ? past : Mathf.Lerp(HullForm.Joint, HullForm.End(strake + 1), along);
            Cut cut = At(strake, side, past, high, 0f);
            return new Frame(Vector3.Lerp(cut.LowOut, cut.HighOut, share), cut.Along, cut.Out, Vector3.Cross(cut.Along, cut.Out).normalized);
        }

        /// <summary>The four edges of a board at one place along it, the ways out of the hull and up the board, and how far along it is.</summary>
        private readonly struct Cut
        {
            public Cut(Vector3 lowOut, Vector3 lowIn, Vector3 highOut, Vector3 highIn, Vector3 along, float run)
            {
                (LowOut, LowIn, HighOut, HighIn, Along, Run) = (lowOut, lowIn, highOut, highIn, along, run);
                Up = (highOut - lowOut).normalized;
                Vector3 way = Vector3.Cross(along, Up).normalized;
                Out = Vector3.Dot(way, lowOut - lowIn) < 0f ? way * -1f : way;
            }

            public Vector3 LowOut { get; }
            public Vector3 LowIn { get; }
            public Vector3 HighOut { get; }
            public Vector3 HighIn { get; }
            public Vector3 Along { get; }
            public Vector3 Up { get; }
            public Vector3 Out { get; }
            public float Run { get; }
        }

        private List<Cut> Cuts(int strake, float side, float from, float to)
        {
            float low = Mathf.Min(to, HullForm.End(strake)), high = Mathf.Min(to, HullForm.End(strake + 1)), run = 0f;
            int steps = to <= 0f ? 1 : Mathf.Max(1, Mathf.CeilToInt((low - from) / Step));
            List<Cut> cuts = new List<Cut>();
            for (int i = 0; i <= steps; i++)
            {
                float share = (float)i / steps, a = Mathf.Lerp(from, low, share), b = Mathf.Lerp(from, high, share);
                Cut cut = At(strake, side, a, b, run);
                if (cuts.Count > 0)
                    cut = At(strake, side, a, b, run += Vector3.Distance(cuts[cuts.Count - 1].LowOut, cut.LowOut));
                cuts.Add(cut);
            }
            return cuts;
        }

        /// <summary>How far a strake's foot stands off its line, over the head of the one below: a board's thickness, fading toward the stem.</summary>
        public static float Lap(int strake, float past) => HullForm.Thick * Mathf.Lerp(1f, Faded, Mathf.Clamp01((past / HullForm.End(strake) - 0.5f) * 2f));

        private Cut At(int strake, float side, float low, float high, float run)
        {
            float step = Lap(strake, low);
            Vector3 foot = HullForm.At(strake, low), out_ = HullForm.Out(strake, low);
            Vector3 head = HullForm.At(strake + 1, high) + HullForm.Up(strake, high) * Behind, top = HullForm.Out(strake + 1, high);
            Vector3 way = HullForm.Along(strake, low) + HullForm.Along(strake + 1, high);
            return new Cut(Place(foot + out_ * (step + HullForm.Thick), side), Place(foot + out_ * step, side),
                Place(head + top * HullForm.Thick, side), Place(head, side), new Vector3(way.x * side, way.y, way.z).normalized, run);
        }

        // One long side of the board through these lines: 1 the outer face, -1 the inner one, 0 its lower edge, 2 its top edge.
        private void Strip(List<Cut> cuts, Swatch swatch, float facing, params System.Func<Cut, Vector3>[] lines)
        {
            MeshPart part = Shape.Part(swatch.Look);
            float wide = cuts.Max(c => Vector3.Distance(lines[0](c), lines[lines.Length - 1](c)));
            Vector2 size = new Vector2(cuts[cuts.Count - 1].Run, wide), place = swatch.Place(size.x, wide, Shape.Random);
            for (int i = 0; i + 1 < lines.Length; i++)
            {
                int first = part.Points.Count;
                foreach (Cut cut in cuts)
                {
                    foreach (int end in new[] { i, i + 1 })
                        part.Vertex(lines[end](cut), Normal(cut, lines, end, facing), swatch.At(cut.Run, Vector3.Distance(lines[0](cut), lines[end](cut)), size, place));
                }
                for (int k = 0; k + 1 < cuts.Count; k++)
                {
                    part.Triangle(first + k * 2, first + k * 2 + 1, first + k * 2 + 3);
                    part.Triangle(first + k * 2, first + k * 2 + 3, first + k * 2 + 2);
                }
            }
        }

        // Square to the board and to its lines; the round side of a split log is smooth from line to line.
        private static Vector3 Normal(Cut cut, System.Func<Cut, Vector3>[] lines, int i, float facing)
        {
            Vector3 across = lines[Mathf.Min(i + 1, lines.Length - 1)](cut) - lines[Mathf.Max(i - 1, 0)](cut);
            Vector3 toward = facing == 0f ? cut.Up * -1f : facing == 2f ? cut.Up : cut.Out * facing;
            Vector3 normal = Vector3.Cross(cut.Along, across).normalized;
            return Vector3.Dot(normal, toward) < 0f ? normal * -1f : normal;
        }

        private void Close(Cut cut, Cut next, (float Across, float Out)[] face, int strake)
        {
            List<Vector3> corners = new List<Vector3> { cut.HighIn, cut.LowIn };
            corners.AddRange(face.Select(f => Vector3.LerpUnclamped(cut.LowOut, cut.HighOut, f.Across) + cut.Out * f.Out));
            Swatch end = Wood.Strake.End;
            Vector2 size = new Vector2(Vector3.Distance(cut.LowOut, cut.HighOut), 0.2f);
            Vector3 way = Vector3.Dot(cut.LowOut - next.LowOut, cut.Along) < 0f ? cut.Along * -1f : cut.Along;
            // Set back a little, so where two pieces meet neither's sawn end shows; every other one more, for they lap.
            way *= strake % 2 == 0 ? 0.004f : 0.008f;
            Shape.Part(end.Look).Polygon(corners.ConvertAll(c => c - way), corners.ConvertAll(c => end.At(Vector3.Dot(c - cut.LowIn, cut.Up), Vector3.Dot(c - cut.LowIn, cut.Out), size, Vector2.zero)), way.normalized);
        }
    }
}
