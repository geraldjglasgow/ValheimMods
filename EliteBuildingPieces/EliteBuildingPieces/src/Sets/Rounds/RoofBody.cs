using EliteBuildingPieces.Kit;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Rounds
{
    /// <summary>
    /// What every eighth of a round roof has under its covering: the ring it lies on the wall with, wide enough to close
    /// both a stone wall a metre thick and a thin wooden one; the ceiling seen from inside; half a rafter along each side,
    /// which the next eighth's makes whole; its share of the finial; colliders and snap points.
    /// </summary>
    public sealed class RoofBody
    {
        private const float Half = RingWork.Half, In = TowerRing.Inner - 0.04f, Out = TowerRing.Outer + 0.42f;

        private readonly Shape s;
        private readonly RoofLine line;
        private readonly RingWork ring;
        private readonly RoofWork work;

        public RoofBody(Shape s, RoofLine line)
        {
            (this.s, this.line) = (s, line);
            (ring, work) = (new RingWork(s, TowerRing.Heart), new RoofWork(s, line));
        }

        /// <summary>The ring on the wall, from inside the tower to under the eave.</summary>
        public void Plate(Swatch swatch, float high, float chamfer) => ring.Rail(swatch, 5, (-Half, Half), (In, Out), (0f, high), chamfer);

        /// <summary>The ceiling, in boards or stones from the ring to the point.</summary>
        public void Ceiling(Swatch swatch, int count)
        {
            for (int i = 0; i < count; i++)
            {
                (float, float) turn = (-Half + TowerRing.Section * i / count, -Half + TowerRing.Section * (i + 1) / count);
                work.Lengths(0f, line.Length, (low, high, _, _) => work.Band(swatch, 1, turn, (low, high), (0f, 0.02f), 0f, n => n.z > -0.8f));
            }
        }

        /// <summary>Half a rafter along each side, this deep under the ceiling and up to the covering.</summary>
        public void Rafters(Swatch swatch, float wide, float deep, float over)
        {
            foreach (float side in new[] { 1f, -1f })
            {
                Vector3 inward = TowerRing.At(side * Half - side * 90f, wide, 0f);
                work.Lengths(0f, line.Length - 0.3f, (low, high, _, _) => Bent.Lay(s, Solid.Box(new Vector3(0f, low, -deep), new Vector3(1f, high, over)),
                    p => TowerRing.Heart.Point(line.At(side * Half, p.y, p.z) + inward * p.x), swatch, 1, n => Mathf.Abs(n.y) > 0.8f || n.z > 0.8f));
            }
        }

        /// <summary>
        /// The section's eighth of the finial: the outline (metres from the middle, metres over the roof's point) in flat
        /// faces of 45 degrees, eight-sided when the roof is whole.
        /// </summary>
        public void Finial(Swatch swatch, params Vector2[] outline)
        {
            for (int i = 0; i + 1 < outline.Length; i++)
            {
                Vector2 low = outline[i], high = outline[i + 1];
                float wide = Mathf.Max(low.x, high.x), length = Mathf.Max(0.02f, Vector2.Distance(low, high)), foot = line.Top;
                bool first = i == 0;
                Solid part = Solid.Box(new Vector3(-wide * 0.4f, 0f, 0f), new Vector3(wide * 0.4f, length, 1f));
                Bent.Lay(s, part, p => ring.At(p.x / (wide * 0.4f) * Half, p.z * Mathf.Lerp(low.x, high.x, p.y / length), foot + Mathf.Lerp(low.y, high.y, p.y / length)), swatch, 1,
                    n => n.z < -0.8f || n.y > 0.8f || (n.y < -0.8f && !first));
            }
        }

        /// <summary>The post the rafters meet in, its turned end hanging under the ceiling.</summary>
        public void Boss(Swatch swatch)
        {
            if (line == RoofLine.Dome)
                Finial(swatch, new Vector2(0f, -0.5f), new Vector2(0.2f, -0.42f), new Vector2(0.36f, -0.26f), new Vector2(0.36f, -0.02f));
            else
                Finial(swatch, new Vector2(0f, -1.25f), new Vector2(0.15f, -1.1f), new Vector2(0.24f, -0.84f), new Vector2(0.24f, -0.2f));
        }

        /// <summary>A collar over the covering's last course (on a dome a flat one), a turned knob and a spike.</summary>
        public void Spike(Swatch swatch, float scale)
        {
            Vector2[] collar = line == RoofLine.Dome ? new[] { new Vector2(0.62f, 0f), new Vector2(0.58f, 0.24f) } : new[] { new Vector2(0.56f, -0.42f), new Vector2(0.4f, 0.12f) };
            float foot = collar[1].y;
            Finial(swatch, collar[0], collar[1], Up(0.17f, 0.12f), Up(0.15f, 0.26f), Up(0.27f, 0.42f), Up(0.24f, 0.56f), Up(0.1f, 0.7f), Up(0f, 1.25f));
            Vector2 Up(float radius, float y) => new Vector2(radius * scale, foot + y * scale);
        }
        /// <summary>Boxes along the roof and under its ring; the wall's snap points at its foot, and the roof's point.</summary>
        public void Close(int steps, float thick)
        {
            const float each = TowerRing.Section / 3f;
            for (int i = 0; i < 3; i++)
                s.Collider(TowerRing.Heart.TurnY(-Half + each * (i + 0.5f)).Move(0f, 0.1f, (In + Out) * 0.5f), new Vector3(2f * Out * Mathf.Tan(each * 0.5f * Mathf.Deg2Rad), 0.2f, Out - In));
            for (int i = 0; i < steps; i++)
            {
                float low = line.Length * i / steps, high = line.Length * (i + 1) / steps;
                int across = line.Radius(low) > 1.6f ? 2 : 1;
                for (int k = 0; k < across; k++)
                    Slab(-Half + TowerRing.Section * (k + 0.5f) / across, TowerRing.Section / across, low, high, thick);
            }
            TowerRing.Snaps(s, "bottom", 0f);
            Vector3 top = ring.At(0f, 0f, line.Top);
            s.Snap("top", top.x, top.y, top.z);
        }

        // A flat box over a stretch of the roof, its outer face the covering's.
        private void Slab(float turn, float degrees, float low, float high, float thick)
        {
            Vector3 a = TowerRing.Heart.Point(line.At(turn, low, 0f)), b = TowerRing.Heart.Point(line.At(turn, high, 0f)), x = TowerRing.At(turn + 90f, 1f, 0f);
            Vector3 up = (b - a).normalized, out_ = Vector3.Cross(x, up);
            float wide = 2f * line.Radius(low) * Mathf.Tan(degrees * 0.5f * Mathf.Deg2Rad);
            // The ring's own way: x round it, y out of the roof, z down its slope.
            Frame box = new Frame((a + b) * 0.5f, x, out_, up * -1f).Move(0f, thick * 0.5f - 0.04f, 0f);
            s.Collider(box, new Vector3(wide, thick, Vector3.Distance(a, b)));
        }
    }
}
