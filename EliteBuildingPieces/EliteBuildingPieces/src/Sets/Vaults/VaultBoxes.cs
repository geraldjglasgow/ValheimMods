using EliteBuildingPieces.Kit;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Vaults
{
    /// <summary>
    /// The four vault pieces' colliders: upright boxes, none turned, that fill each vault from its
    /// underside up to its flat top at y = 1. One box lies over the whole crown; outward of it, step
    /// by step, boxes reach from their inner edge to the grid line, so a side's steps or a corner's
    /// posts lie inside one another and every box's top meets the neighbours' tops at one level
    /// floor. A box's lower side lies on the underside halfway along its step, and the steps' edges
    /// are spaced so the arch's height falls in even drops: near the foot the arch is steep, so even
    /// widths would leave the drops uneven and the lower sides far from the stone.
    /// </summary>
    public static class VaultBoxes
    {
        private const float Crown = 1f, End = 1f, Web = VaultForm.Web;
        private const float Low = VaultForm.Low, High = VaultForm.High;

        // Where the springing course takes over at the foot: the grid line less how far the course
        // stands in. From there the vault is solid down to its bottom.
        private const float Foot = VaultForm.Half - VaultForm.ImpostIn;

        /// <summary>The barrel's colliders: a box over the crown and, one pair each side, the nested
        /// steps from the crown's edge to the grid lines, their lower sides on the underside.</summary>
        public static void Barrel(Shape s)
        {
            CrownBox(s, -Crown, Crown, -End, End);
            foreach (float side in new[] { 1f, -1f })
                Steps(s, 0f, side);
        }

        /// <summary>The half vault's colliders: a box over the crown, whose middle stands at x = -1,
        /// and the steps on its one side toward the foot at x = 1.</summary>
        public static void Leaning(Shape s)
        {
            CrownBox(s, -End, 0f, -End, End);
            Steps(s, -End, 1f);
        }

        /// <summary>The cross vault's colliders: a box over the crown, four corner posts of nested
        /// squares, and one box along each arm, whose underside stays high along the axes.</summary>
        public static void Cross(Shape s)
        {
            CrownBox(s, -Crown, Crown, -Crown, Crown);
            foreach (float sx in new[] { 1f, -1f })
                foreach (float sz in new[] { 1f, -1f })
                    Posts(s, sx, sz);
            Arms(s);
        }

        /// <summary>The end wall's colliders: the half round itself, solid from y = -1 up to a
        /// stepped copy of the arch's height, as deep as the stone's walls and its middle at z = 0.</summary>
        public static void EndWall(Shape s, float deep)
        {
            float z0 = deep * -0.5f, z1 = deep * 0.5f;
            Slab(s, -Crown, Crown, z0, z1, Middle);
            float edge = Near(VaultForm.Rise(Crown) * 0.5f);
            foreach (float side in new[] { 1f, -1f })
            {
                Slab(s, side * Crown, side * edge, z0, z1, Low + (VaultForm.Rise(Crown) + VaultForm.Rise(edge)) * 0.5f);
                Slab(s, side * edge, side * Web, z0, z1, Low + VaultForm.Rise(edge) * 0.5f);
            }
        }

        // The crown's box: over the whole crown, its lower side halfway between the underside at the
        // arch's middle and at the crown's edge, its top at the vault's flat top.
        private static void CrownBox(Shape s, float x0, float x1, float z0, float z1) =>
            Box(s, x0, x1, z0, z1, Middle, High);

        // One side's nested steps: three under the arch's curve, their edges where the arch's height
        // has fallen in even drops, then the foot's box, where the vault is solid to its bottom. Each
        // reaches from its inner edge to the grid line; `mid` is where the arch's middle stands in x.
        private static void Steps(Shape s, float mid, float sx)
        {
            float from = Crown;
            for (int i = 0; i < 2; i++)
            {
                float to = Edge(i + 1);
                Side(s, mid, sx, from, to);
                from = to;
            }
            Side(s, mid, sx, from, Foot);
            Side(s, mid, sx, Foot, VaultForm.Half);
        }

        // One step's box across the piece: from its inner edge to the grid line, across the whole
        // depth, its lower side on the underside halfway along it.
        private static void Side(Shape s, float mid, float sx, float from, float to) =>
            Box(s, mid + sx * from, mid + sx * VaultForm.Half, -End, End, Bottom(from, to), High);

        // One corner's posts: squares from their inner edges to the grid lines in both directions,
        // the inner ones reaching less far down, following the underside.
        private static void Posts(Shape s, float sx, float sz)
        {
            float from = Crown;
            for (int i = 0; i < 2; i++)
            {
                float to = Edge(i + 1);
                Post(s, sx, sz, from, to);
                from = to;
            }
            Post(s, sx, sz, from, Foot);
            Post(s, sx, sz, Foot, VaultForm.Half);
        }

        // One corner post's box: a square from its inner edge to the grid lines.
        private static void Post(Shape s, float sx, float sz, float from, float to) =>
            Box(s, sx * from, sx * VaultForm.Half, sz * from, sz * VaultForm.Half, Bottom(from, to), High);

        // The arms' boxes: one along each arm from the crown's edge to the grid line. The arm's
        // underside is the arch over its width, so the lower side lies on it halfway across.
        private static void Arms(Shape s)
        {
            foreach (float sx in new[] { 1f, -1f })
                Box(s, sx * Crown, sx * VaultForm.Half, -Crown, Crown, Middle, High);
            foreach (float sz in new[] { 1f, -1f })
                Box(s, -Crown, Crown, sz * Crown, sz * VaultForm.Half, Middle, High);
        }

        // A slab standing on the piece's bottom, up to `top`.
        private static void Slab(Shape s, float x0, float x1, float z0, float z1, float top) =>
            Box(s, x0, x1, z0, z1, Low, top);

        // The underside at a distance from the arch's middle: the arch's own height, or, from the
        // foot line out, the springing course's bottom.
        private static float Under(float d) =>
            d < Foot ? Low + VaultForm.Rise(d) : Low;

        // A step's lower side: the underside halfway along it; from the foot line out, the bottom.
        private static float Bottom(float from, float to) =>
            from >= Foot ? Low : Low + (VaultForm.Rise(from) + VaultForm.Rise(to)) * 0.5f;

        // The vault's middle height: the underside at the arch's middle and at the crown's edge,
        // averaged, as the crown's and the arms' lower sides.
        private static float Middle => (Under(0f) + Under(Crown)) * 0.5f;

        // The nth step edge outward of the crown: where the arch's height has fallen n even drops
        // on its way down to the foot line.
        private static float Edge(int n) => Near(VaultForm.Rise(Crown) - Drop * n);

        // One even drop of the arch's height, from the crown's edge down to the foot line.
        private static float Drop => (VaultForm.Rise(Crown) - VaultForm.Rise(Foot)) / 3f;

        // The distance from the arch's middle at which the arch's height is `rise`, on its own curve.
        private static float Near(float rise) =>
            Mathf.Sqrt(Mathf.Max(0f, Web * Web - rise * rise));

        // An upright box between two edges across, two edges along, from one height to another.
        private static void Box(Shape s, float x0, float x1, float z0, float z1, float bottom, float top) =>
            s.Collider(Frame.At((Mathf.Min(x0, x1) + Mathf.Max(x0, x1)) * 0.5f, (bottom + top) * 0.5f,
                (Mathf.Min(z0, z1) + Mathf.Max(z0, z1)) * 0.5f),
                new Vector3(Mathf.Abs(x1 - x0), top - bottom, Mathf.Abs(z1 - z0)));
    }
}