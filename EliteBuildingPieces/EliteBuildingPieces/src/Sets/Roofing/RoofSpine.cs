using System.Collections.Generic;
using EliteBuildingPieces.Kit;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Roofing
{
    /// <summary>
    /// The line where two sides of a roof meet: a ridge, a hip or a valley. What covers it is an outline drawn across the
    /// line and carried along it: metres to the side, and metres up from where the two sides' snap lines meet.
    /// </summary>
    public sealed class RoofSpine
    {
        private readonly Shape shape;
        private readonly Frame at;
        private readonly float fall, tall;

        /// <summary>From its low end to its high one; the normal is that of either side.</summary>
        public RoofSpine(Shape shape, Vector3 low, Vector3 high, Vector3 normal, bool valley) : this(shape, low, high, normal, new Vector3(0f, 1f, 0f), valley)
        {
        }

        /// <summary>One between two sides that do not fall alike: it leans over to lie evenly on both.</summary>
        public RoofSpine(Shape shape, Vector3 low, Vector3 high, Vector3 normal, Vector3 other) : this(shape, low, high, normal, normal + other, false)
        {
        }

        private RoofSpine(Shape shape, Vector3 low, Vector3 high, Vector3 normal, Vector3 middle, bool valley)
        {
            Vector3 along = (high - low).normalized, side = Vector3.Cross(along, middle).normalized;
            Vector3 up = Vector3.Cross(side, along);
            if (up.y < 0f)
                (side, up) = (side * -1f, up * -1f);
            (this.shape, at, Length) = (shape, new Frame(low, side, along, up), Vector3.Distance(low, high));
            fall = Mathf.Abs(Vector3.Dot(normal, side)) / Vector3.Dot(normal, up) * (valley ? -1f : 1f);
            tall = Mathf.Sqrt(1f + fall * fall);
            Valley = valley;
        }

        public float Length { get; }
        public bool Valley { get; }

        /// <summary>How far the two sides fall for each metre away from the line.</summary>
        public float Fall => fall;

        /// <summary>A level one on top of the roof, else it climbs.</summary>
        public bool Level => Mathf.Abs(at.Y.y) < 0.01f;

        public Shape Shape => shape;

        /// <summary>As a side's (<see cref="RoofPlane.Hair"/>): how far faces of the cap are kept from others in their plane.</summary>
        public float Hair { get; set; }

        /// <summary>
        /// How wide its cap is for what it would be: where one laps over another they differ a little, or their sides would lie in one plane.
        /// </summary>
        public float Wide { get; set; } = 1f;

        /// <summary>The least half width of the beam under it, and how far below the line that has to reach.</summary>
        public Vector2 Least { get; set; }

        /// <summary>How far a ridge's cap stands out past the deck at either end.</summary>
        public float Past => Level ? Hair : 0f;

        /// <summary>How high a layer lies this far to the side, when it lies this far out of the roof's sides.</summary>
        public float Height(float side, float lift) => lift * tall - fall * Mathf.Abs(side);

        /// <summary>The spine's frame so far along it: x to the side, y along, z up.</summary>
        public Frame Place(float along) => at.Move(0f, along, 0f);

        /// <summary>
        /// Carries an outline along the line, its ends closed. The outline goes from left to right over its top (and back
        /// underneath, where that shows). Raised at its low end, it laps over the next one below. Its ends show another
        /// outline where part of them lies in a face of the deck.
        /// </summary>
        public void Carry(Swatch swatch, IReadOnlyList<Vector2> outline, float from, float to, float raise = 0f, IReadOnlyList<Vector2> end = null)
        {
            float girth = 0f, run = 0f;
            for (int i = 0; i + 1 < outline.Count; i++)
                girth += Vector2.Distance(outline[i], outline[i + 1]);
            Vector2 size = new Vector2(to - from, girth), place = swatch.Place(size.x, girth, shape.Random);
            for (int i = 0; i + 1 < outline.Count; i++)
            {
                Vector2 a = outline[i], b = outline[i + 1], way = (b - a).normalized;
                float next = run + Vector2.Distance(a, b);
                Vector3[] corners = { Low(a, from, raise), Low(b, from, raise), High(b, to), High(a, to) };
                Vector2[] map = { swatch.At(0f, run, size, place), swatch.At(0f, next, size, place), swatch.At(size.x, next, size, place), swatch.At(size.x, run, size, place) };
                shape.Part(swatch.Look).Polygon(corners, map, at.Way(new Vector3(-way.y, 0f, way.x)));
                run = next;
            }
            End(swatch.End, end ?? outline, from, raise, -1f);
            End(swatch.End, end ?? outline, to, 0f, 1f);
        }

        private Vector3 Low(Vector2 p, float along, float raise) => at.Point(new Vector3(p.x * Wide, along, p.y + raise));

        private Vector3 High(Vector2 p, float along) => at.Point(new Vector3(p.x * Wide, along, p.y));

        private void End(Swatch swatch, IReadOnlyList<Vector2> outline, float along, float raise, float way)
        {
            Vector2 min = outline[0], max = min;
            foreach (Vector2 p in outline)
                (min, max) = (Vector2.Min(min, p), Vector2.Max(max, p));
            Vector2 size = max - min;
            Vector3[] corners = new Vector3[outline.Count];
            Vector2[] map = new Vector2[outline.Count];
            for (int i = 0; i < corners.Length; i++)
            {
                corners[i] = Low(outline[i], along, raise);
                map[i] = swatch.At(outline[i].x - min.x, outline[i].y - min.y, size, Vector2.zero);
            }
            shape.Part(swatch.Look).Polygon(corners, map, at.Y * way);
        }

        /// <summary>How far a cap's edges reach down past the covering's highest parts, to its lowest.</summary>
        public const float Skirt = 0.075f;

        /// <summary>The outline of two boards leaning together over the line, this wide each and this thick, lying at this lift.</summary>
        public Vector2[] Saddle(float wide, float lift, float thick, float skirt = Skirt)
        {
            float low = Height(wide, lift), top = low + thick;
            return Closed(new Vector2(-wide, low - skirt), new Vector2(-wide, top), new Vector2(0f, Height(0f, lift) + thick), new Vector2(wide, top), new Vector2(wide, low - skirt));
        }

        /// <summary>Closed underneath on a hip, whose low end hangs out over the eave; a ridge's cap is never seen from below.</summary>
        public Vector2[] Closed(params Vector2[] outline)
        {
            if (Level)
                return outline;
            System.Array.Resize(ref outline, outline.Length + 1);
            outline[outline.Length - 1] = outline[0];
            return outline;
        }

        /// <summary>The outline of a board lying flat in a valley, its edges on either side at this lift; seen from below at its low end.</summary>
        public Vector2[] Trough(float wide, float lift, float thick, float bevel = 0.03f)
        {
            float low = Height(wide, lift) - 0.012f;
            return new[]
            {
                new Vector2(-wide, low), new Vector2(-wide, low + thick - bevel), new Vector2(bevel - wide, low + thick), new Vector2(wide - bevel, low + thick),
                new Vector2(wide, low + thick - bevel), new Vector2(wide, low), new Vector2(-wide, low),
            };
        }
    }
}
