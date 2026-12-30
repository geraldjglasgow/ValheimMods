using EliteBuildingPieces.Kit;
using EliteBuildingPieces.Sets.Foundations;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Garden
{
    /// <summary>
    /// Stepping stones in the three stones: a metre of path, one flat stone for each foot and a small one beside them, sunk into
    /// the ground. Plain stone is the game's fieldstone pressed flat on top; marble and grausten are sawn slabs with broken
    /// edges.
    /// </summary>
    internal static class SteppingStones
    {
        private const float Top = 0.055f, Deep = 0.2f;

        // Each: across the path, along it, how long, how broad, how far turned.
        private static readonly (float X, float Z, float Long, float Broad, float Turn)[] stones =
        {
            (-0.19f, -0.25f, 0.6f, 0.44f, 12f), (0.18f, 0.25f, 0.56f, 0.46f, -16f), (0.36f, -0.2f, 0.25f, 0.2f, 40f),
        };

        public static void Path(Shape s, Mason m)
        {
            Laying laying = m.Sawn ? null : new Laying(s);
            for (int i = 0; i < stones.Length; i++)
            {
                (float x, float z, float wide, float broad, float turn) = stones[i];
                float top = Top - i * 0.006f;
                Frame at = Frame.At(x, 0f, z).TurnY(turn);
                if (laying != null)
                    Rough(s, laying, at, wide, broad, top);
                else
                    Sawn(s, m, at, wide, broad, top);
                s.Collider(at.Move(0f, (top - Deep) * 0.5f, 0f), new Vector3(wide * 0.92f, top + Deep, broad * 0.92f));
            }
            foreach (float z in new[] { -0.5f, 0.5f })
                s.Snap("end", 0f, 0f, z);
        }

        // A fieldstone bigger than its place, everything above the top pressed level.
        private static void Rough(Shape s, Laying laying, Frame at, float wide, float broad, float top) =>
            laying.Put(at.Move(0f, -0.06f, 0f), new Vector3(wide * 1.12f, 0.42f, broad * 1.15f), Vector3.one * -10f, new Vector3(10f, top, 10f));

        // An uneven eight-sided slab, its upper edge taken off.
        private static void Sawn(Shape s, Mason m, Frame at, float wide, float broad, float top)
        {
            Solid slab = Solid.Box(new Vector3(-wide, -Deep, -broad), new Vector3(wide, top, broad));
            for (int i = 0; i < 8; i++)
            {
                float angle = (i * 45f + s.Vary(-13f, 13f)) * Mathf.Deg2Rad, reach = s.Vary(0.45f, 0.53f);
                Vector3 way = new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle)), off = new Vector3(way.x * wide, 0f, way.z * broad) * reach;
                Vector3 normal = new Vector3(way.x / wide, 0f, way.z / broad).normalized;
                slab.Cut(off, normal);
                slab.Cut(off + new Vector3(0f, top - 0.022f, 0f), normal + new Vector3(0f, s.Vary(0.8f, 1.2f), 0f));
            }
            s.Add(slab, at, m.Face);
        }
    }
}
