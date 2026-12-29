using EliteBuildingPieces.Kit;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Grounds
{
    /// <summary>The sides of a course nobody sees: its head under another course, its back under water.</summary>
    [System.Flags]
    public enum Unseen
    {
        None = 0,
        Head = 1,
        Back = 2,
    }

    /// <summary>
    /// Round stonework of any size in any stone: courses of hewn blocks bent onto a ring, their joints one over the other's
    /// middle, and leaning outward where asked (a bowl). The well's wall and the fountain's bowls are laid with it.
    /// </summary>
    public static class StoneRing
    {
        /// <summary>
        /// One course round the shape's y: from the inner to the outer radius, standing on a height, of so many blocks, the
        /// first one turned by so many degrees. Flare: how much farther out its top is than its foot. Unseen: what of it is
        /// hidden, and left out of the rough blocks.
        /// </summary>
        public static void Course(Shape s, Mason m, Vector2 radii, float bottom, float high, int blocks, float turn, float flare = 0f, Unseen unseen = Unseen.None)
        {
            float each = 360f / blocks, middle = (radii.x + radii.y) * 0.5f, thick = radii.y - radii.x;
            float length = each * Mathf.Deg2Rad * middle, uneven = m.Sawn ? 0f : 0.014f;
            for (int i = 0; i < blocks; i++)
            {
                float at = turn + each * i, out_ = middle + s.Vary(-uneven, uneven), up = bottom + high * 0.5f + s.Vary(-uneven, uneven) * 0.5f;
                Stone(m, new Vector3(length, high, thick), unseen)
                    .Map(p => At(at + p.x / length * each, out_ + p.z + flare * p.y / high, up + p.y)).Lay(s);
            }
        }

        // The rough block without the foot and the head the courses under and over it hide, and without what else is hidden.
        private static Hewn Stone(Mason m, Vector3 size, Unseen unseen)
        {
            if (m.Sawn)
                return m.Sized(size);
            Hewn block = m.Block().Cut(new Vector3(0f, -0.46f, 0f), new Vector3(0f, -1f, 0f));
            if ((unseen & Unseen.Head) != 0)
                block.Cut(new Vector3(0f, 0.46f, 0f), new Vector3(0f, 1f, 0f));
            if ((unseen & Unseen.Back) != 0)
                block.Cut(new Vector3(0f, 0f, -0.2f), new Vector3(0f, 0f, -1f));
            return block.Scale(size.x * 1.01f, size.y * 1.13f, size.z);
        }

        /// <summary>A point of a ring: degrees round from z (to +x), metres out, and its height.</summary>
        public static Vector3 At(float degrees, float radius, float y)
        {
            float a = degrees * Mathf.Deg2Rad;
            return new Vector3(Mathf.Sin(a) * radius, y, Mathf.Cos(a) * radius);
        }

        /// <summary>Collider boxes round a ring wall, each a flat piece of it.</summary>
        public static void Colliders(Shape s, Vector2 radii, float bottom, float high, int count)
        {
            float each = 360f / count, wide = 2f * radii.y * Mathf.Tan(each * 0.5f * Mathf.Deg2Rad);
            for (int i = 0; i < count; i++)
                s.Collider(Frame.Identity.TurnY(each * i).Move(0f, bottom + high * 0.5f, (radii.x + radii.y) * 0.5f), new Vector3(wide, high, radii.y - radii.x));
        }
    }
}
