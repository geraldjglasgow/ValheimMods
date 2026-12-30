using System.Collections.Generic;
using EliteBuildingPieces.Kit;
using EliteBuildingPieces.Sets.StoneBasics;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Diagonals
{
    /// <summary>
    /// The stone pieces from corner to corner of a tile: half a floor block, the walls and the lintel. Walls of stone and black
    /// marble are 1 m thick and stand on the tile's line with a face, as the game's snap points set them: their square ends
    /// meet the straight walls' edge to edge outside and run into them inside. Grausten's stand on it with their middle,
    /// as wooden ones do, and have the same corner posts.
    /// </summary>
    public static class DiagonalMasonry
    {
        // A hair lower than the walls it runs into, or their tops would lie in one plane.
        private const float Half = Diagonal.Half, Sunk = 0.004f, Slab = 4f;

        // ---- Floor ----

        /// <summary>
        /// The game's 2 m floor block cut through, its new edge taken off like the others. Grausten's is 2 cm wider than its tile:
        /// this one is not, and a hair lower, so the whole tile beside it lies over it and not in one plane with it.
        /// </summary>
        public static void Floor(Shape s, Mason m)
        {
            bool thin = Ashlar.Thin(m);
            float half = thin ? 0.25f : 0.5f, edge = thin ? 0.02f : 0.035f;
            Hewn block = thin ? Hewn.From("Piece_grausten_floor_2x2", "new/high", m.Face.Look).Scale(0.98f, 1.25f, 0.98f) : Hewn.From("stone_floor_2x2", "new/high", Looks.StoneFloor);
            Vector3 cut = new Vector3(-1f, 0f, -1f), in_ = new Vector3(edge, 0f, edge) * 0.7071f;
            foreach (float way in new[] { 1f, -1f })
                block.Cut(in_ + new Vector3(0f, way * half, 0f), cut.normalized + new Vector3(0f, way, 0f), m.Face);
            block.Cut(Vector3.zero, cut, m.Face).Lay(s, Frame.At(0f, thin ? -0.002f : 0f, 0f));
            DiagonalFloors.Colliders(s, 0f, half * 2f, false);
            string side = thin ? " $hud_snappoint_edge" : "";
            foreach ((float x, float z) in new[] { (1f, 1f), (1f, -1f), (-1f, 1f) })
            {
                s.Snap("top" + side, x, half, z);
                s.Snap("bottom" + side, x, -half, z);
            }
        }

        // ---- Walls ----

        /// <summary>2 m high on the frame of the stone's own walls: the pivot in the middle, in grausten at the foot.</summary>
        public static void Wall(Shape s, Mason m) => Panel(s, m, 2f);

        /// <summary>1 m high.</summary>
        public static void HalfWall(Shape s, Mason m) => Panel(s, m, 1f);

        private static void Panel(Shape s, Mason m, float high)
        {
            float bottom = Ashlar.Thin(m) ? 0f : high * -0.5f, deep = Ashlar.Deep(m);
            Frame middle = Frame.At(0f, bottom + high * 0.5f - Sunk, 0f);
            if (m.Sawn)
                m.Sized(new Vector3(Half * 2f, high, deep)).Lay(s, middle);
            else if (high > 1.5f)
                m.Slab().Scale(Half * 2f / Slab, 1f, 1f).Lay(s, middle);
            else
                m.Long().Scale(Half, 1f, 1f).Lay(s, middle);
            Bounds(s, m, bottom, bottom + high);
        }

        // What every wall and lintel ends with: grausten's posts, the collider and the snap points of the stone's own walls.
        private static void Bounds(Shape s, Mason m, float bottom, float top)
        {
            if (Ashlar.Thin(m))
                Diagonal.Posts(s, bottom - Sunk * 2f, top - Sunk * 2f, 0.2f, m.Face, 0.022f);
            s.Collider(Frame.At(0f, (bottom + top) * 0.5f, 0f), new Vector3(Half * 2f, top - bottom, Ashlar.BoxDeep(m)));
            foreach (float x in new[] { Half, -Half })
            {
                Ashlar.Snaps(s, m, "top", x, top);
                Ashlar.Snaps(s, m, "bottom", x, bottom);
            }
        }

        // ---- Lintel ----

        /// <summary>1 m high, its middle at the origin: a flat arch round a keystone, for over a door in a diagonal wall.</summary>
        public static void Lintel(Shape s, Mason m)
        {
            const float key = 0.22f;
            float[] cuts = m.Sawn ? new[] { -Half, -1.02f, -0.62f, -key, key, 0.62f, 1.02f, Half } : new[] { -Half, -key, key, Half };
            for (int i = 0; i + 1 < cuts.Length; i++)
                Voussoir(s, m, cuts[i], cuts[i + 1], i == (cuts.Length - 1) / 2 ? 0.07f : 0f);
            Bounds(s, m, -0.5f, 0.5f);
        }

        // One stone of the flat arch: its joints lean outward, the more the further from the middle they are.
        private static void Voussoir(Shape s, Mason m, float left, float right, float proud)
        {
            const float lean = 0.42f;
            float half = Ashlar.Deep(m) * 0.5f + (Ashlar.Thin(m) ? proud * 0.5f : proud), low = -0.5f - Sunk - proud * 0.6f, high = 0.5f - Sunk;
            Vector3 toLeft = new Vector3(-1f, left * lean, 0f).normalized, toRight = new Vector3(1f, -right * lean, 0f).normalized;
            float from = Mathf.Max(-Half, left - Mathf.Abs(left * lean) * 0.5f - 0.02f), to = Mathf.Min(Half, right + Mathf.Abs(right * lean) * 0.5f + 0.02f);
            bool first = left <= -Half, last = right >= Half;
            if (m.Sawn)
            {
                List<Saw> saws = new List<Saw>();
                if (!first)
                    saws.AddRange(Ashlar.Joint(m, left, toLeft, half));
                if (!last)
                    saws.AddRange(Ashlar.Joint(m, right, toRight, half));
                Ashlar.Block(s, m, Frame.Identity, new Vector3(from, low, -half), new Vector3(to, high, half), saws.ToArray());
                return;
            }
            Hewn stone = proud > 0f ? m.Block().Scale(1f, 1f + proud * 0.6f, 1f + proud * 2f).Move(0f, proud * -0.3f, 0f)
                : m.Long().Scale(Half, 1f, 1f);
            if (!first)
                stone.Cut(new Vector3(left, 0f, 0f), toLeft, m.Face);
            if (!last)
                stone.Cut(new Vector3(right, 0f, 0f), toRight, m.Face);
            stone.Lay(s, Frame.At(0f, -Sunk, 0f));
        }
    }
}
