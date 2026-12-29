using System;
using EliteBuildingPieces.Kit;
using EliteBuildingPieces.Sets.Castle;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Defences
{
    /// <summary>
    /// Half a stone bridge arch, 2 m of roadway wide: its foot stands on a pier (x at its low end), its crown meets the other
    /// half, turned round, and the paved road over it is level. Two make a span of 8 m or 12 m from the middle of one pier
    /// to the middle of the next, and halves side by side widen the road. Each half is weighed by the game over its own foot
    /// (<see cref="Foot"/>), so it stands alone on its pier and a bridge can be built out from one bank; its pivot is in the
    /// middle of the road, from where the game measures what stands on it.
    /// </summary>
    public sealed class BridgeArch
    {
        private const float Road = 0.25f, Wide = 2f, FootWide = 0.8f;

        /// <summary>The spans: half the length, how high the road is over the pier's top, the ring's thickness and its stones.</summary>
        public static readonly BridgeArch Eight = new BridgeArch(4f, 2f, 0.44f, 6), Twelve = new BridgeArch(6f, 3f, 0.56f, 8);

        private readonly float length, high, ring, open, rise;
        private readonly int stones;

        private BridgeArch(float length, float high, float ring, int stones)
        {
            (this.length, this.high, this.ring, this.stones) = (length, high, ring, stones);
            (open, rise) = (length - FootWide, high - ring - 0.14f);
        }

        private float Left => length * -0.5f;
        private float Low => high * -0.5f;

        /// <summary>Where it is weighed: over the half metre that stands on the pier.</summary>
        public Action<GameObject> Foot => CastleStone.Weight(Left + 0.42f, Low + 0.5f, 0f);

        public void Half(Shape s, Mason m)
        {
            for (int i = 0; i < stones; i++)
                Voussoir(s, m, i);
            Filling(s, m);
            Paving(s, m);
            Colliders(s);
            for (float x = Left; x <= -Left + 0.01f; x += 2f)
                Both(s, "top", x, -Low);
            Both(s, "bottom", Left, Low);
        }

        private static void Both(Shape s, string place, float x, float y)
        {
            s.Snap(place, x, y, Wide * 0.5f);
            s.Snap(place, x, y, Wide * -0.5f);
        }

        // A point of the ring: 0 at the foot, 1 at the crown, and metres out from the arch's underside.
        private Vector3 Ring(float share, float out_)
        {
            float a = share * 0.5f * Mathf.PI, c = Mathf.Cos(a), n = Mathf.Sin(a);
            Vector3 normal = new Vector3(-c * rise, n * open, 0f).normalized;
            return new Vector3(-Left - open * c, Low + rise * n, 0f) + normal * out_;
        }

        // Where one ring stone ends and the next begins; the last is half a keystone, as wide as half another.
        private float Joint(int i) => Mathf.Min(1f, i / (stones - 0.5f));

        private void Voussoir(Shape s, Mason m, int i)
        {
            float from = Joint(i), to = Joint(i + 1), thick = ring + (i == stones - 1 ? 0.07f : 0f);
            float deep = Wide * 0.5f + (i % 2 == 0 ? 0.075f : 0.045f);
            m.Long().Map(p => Stone(p, from, to, thick, deep)).Lay(s);
        }

        // The long block laid through the arch, bent to the ring: its length across the road, its height out from the opening.
        private Vector3 Stone(Vector3 p, float from, float to, float thick, float deep)
        {
            Vector3 at = Ring(Mathf.LerpUnclamped(from, to, 0.5f - p.z), Mathf.LerpUnclamped(0f, thick, p.y + 0.5f));
            return new Vector3(Mathf.Min(at.x, -Left), at.y, p.x * deep);
        }

        // The masonry between the ring and the road: the big wall slab in upright strips, each cut along the ring's back.
        private void Filling(Shape s, Mason m)
        {
            float sunk = ring * 0.6f, from = Left;
            for (int i = 0; i <= stones; i++)
            {
                Vector3 a = Ring(Joint(Math.Max(0, i - 1)), sunk), b = Ring(Joint(i), sunk);
                float to = i == stones ? -Left : b.x;
                Hewn strip = m.Slab().Map(p => new Vector3(p.x * length / 4f, p.y * high / 2f, Even(p.z) * (Wide - 0.04f)));
                strip.Between(1, -9f, -Low - 0.1f);
                strip.Between(0, i == 0 ? -9f : from, i == stones ? 9f : to);
                if (i > 0)
                    strip.Cut(a, new Vector3(b.y - a.y, a.x - b.x, 0f));
                strip.Lay(s);
                from = to;
            }
        }

        // The slab is only half as thick as the road is wide: its lumps are not stretched with it.
        private static float Even(float z) => Mathf.Abs(z) <= 0.5f ? z : Mathf.Sign(z) * (0.5f + (Mathf.Abs(z) - 0.5f) * 0.3f);

        private void Paving(Shape s, Mason m)
        {
            float top = -Low;
            if (m.Sawn)
            {
                for (float x = Left + 0.5f; x < -Left; x += 1f)
                    m.Sized(new Vector3(1f, Road, Wide), 0.022f).Lay(s, Frame.At(x, top - Road * 0.5f, 0f));
                return;
            }
            Flags(m, -2f).Move(Left + 2f, top - 0.5f, 0f).Lay(s);
            if (length > 4f)
                Flags(m, 0f).Move(-Left - 2f, top - 0.5f, 0f).Lay(s);
        }

        // The paved floor's top from this far along it, two of its tiles wide.
        private static Hewn Flags(Mason m, float from)
        {
            Hewn flags = m.Paving().Between(1, 0.5f - Road, 9f, m.Face).Between(2, Wide * -0.5f, Wide * 0.5f, m.PavingSide);
            return from > -2f ? flags.Between(0, from, 9f) : flags;
        }

        // The road, the foot, and a post of stone from the ring's underside to the road for each ring stone.
        private void Colliders(Shape s)
        {
            float top = -Low;
            Box(s, Left, -Left, top - ring - 0.14f, top);
            Box(s, Left, Left + FootWide, Low, top - 0.4f);
            for (int i = 0; i < stones - 1; i++)
            {
                Vector3 a = Ring(Joint(i), 0f), b = Ring(Joint(i + 1), 0f);
                if (b.y < top - ring - 0.2f)
                    Box(s, a.x, b.x, (a.y + b.y) * 0.5f, top - 0.4f);
            }
        }

        private static void Box(Shape s, float left, float right, float bottom, float top) =>
            s.Collider(Frame.At((left + right) * 0.5f, (bottom + top) * 0.5f, 0f), new Vector3(right - left, top - bottom, Wide));

        /// <summary>
        /// The parapet, 2 m long and 1 m high: its snap points lie at the foot of its outer face (+z), so it stands inside the
        /// road's edge whichever side it is put on.
        /// </summary>
        public static void Parapet(Shape s, Mason m)
        {
            const float deep = 0.42f, body = 0.78f;
            m.Long().Scale(1f, body + 0.02f, deep).Lay(s, Frame.At(0f, body * 0.5f - 0.5f, 0f));
            CastleStone.Coping(m, 2f, deep + 0.14f, 0.25f).Lay(s, Frame.At(0f, body - 0.5f, 0f));
            s.Collider(Frame.Identity, new Vector3(2f, 1f, deep));
            foreach (float x in new[] { 1f, -1f })
                s.Snap("bottom", x, -0.5f, deep * 0.5f);
        }
    }
}
