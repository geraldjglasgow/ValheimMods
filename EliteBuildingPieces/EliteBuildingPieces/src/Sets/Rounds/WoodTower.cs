using EliteBuildingPieces.Kit;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Rounds
{
    /// <summary>
    /// The round tower's wall and battlement in wood, on the stone sections' pivot and snap points, so courses of wood and
    /// stone stand on each other and a stone tower can go on in wood.
    /// </summary>
    public static class WoodTower
    {
        private const float In = TowerRing.Inner, Half = RingWork.Half;

        /// <summary>The wall section, 2 m high round its middle.</summary>
        public static void Wall(Shape s, Timber t)
        {
            RingWork ring = new RingWork(s, TowerRing.Heart);
            WoodRing.Fill(ring, t, -1f, 1f);
            ring.Colliders(TowerRing.Section, 3, 0f, 2f);
            TowerRing.Snaps(s, "top", 1f);
            TowerRing.Snaps(s, "bottom", -1f);
        }

        // Half the merlon in degrees, as the stone battlement's: gaps of one height and width all round a mixed tower.
        private const float Merlon = 10f, High = 0.86f, Rail = 0.09f;

        /// <summary>The battlement section: a breast wall 1 m high, a merlon over its middle, half a gap at each end.</summary>
        public static void Battlement(Shape s, Timber t)
        {
            RingWork ring = new RingWork(s, TowerRing.Heart);
            if (t.Round)
                Palisade(ring, t);
            else
                Boarded(ring, t);
            ring.Colliders(TowerRing.Section, 3, -0.5f, 1f);
            ring.Colliders(Merlon * 2f, 1, 0.48f, 0.96f);
            TowerRing.Snaps(s, "mid", 0f);
            TowerRing.Snaps(s, "bottom", -1f);
        }

        // A rail to lean on in the gaps; the merlon's boards stand behind the breast wall's face, under a cap or cut to points.
        private static void Boarded(RingWork ring, Timber t)
        {
            WoodRing.Fill(ring, t, -1f, -Rail);
            foreach (float side in new[] { 1f, -1f })
            {
                (float, float) gap = side > 0f ? (Merlon - 0.5f, Half) : (-Half, 0.5f - Merlon);
                ring.Rail(t.Frame, 2, gap, (In - 0.03f, In + 0.37f), (-Rail, 0f), 0.02f);
            }
            if (t.Tier == Tier.Yggdrasil || t.Tier == Tier.Timberwood)
            {
                Points(ring, t);
                return;
            }
            ring.Boards(t.Board, 3, (-Merlon, Merlon), (In + 0.03f, In + 0.25f), (-Rail - 0.01f, High), 0.012f);
            ring.Rail(t.Frame, 2, (-Merlon - 1.4f, Merlon + 1.4f), (In - 0.04f, In + 0.33f), (High - 0.01f, High + 0.1f), 0.035f);
        }

        // Pointed boards held by a batten, in Yggdrasil wood by the dvergr's metal.
        private static void Points(RingWork ring, Timber t)
        {
            const int count = 3;
            const float metres = (In + 0.27f) * Mathf.Deg2Rad, each = Merlon * 2f / count, point = 0.2f;
            for (int i = 0; i < count; i++)
            {
                float from = (-Merlon + each * i) * metres, to = from + each * metres, top = High + 0.12f + ring.Shape.Vary(-0.03f, 0.03f);
                Solid board = Bent.Timber(new Vector3(from, -Rail - 0.01f, In + 0.02f + ring.Shape.Vary(0f, 0.02f)), new Vector3(to, top, In + 0.27f), 1, 0.025f);
                Vector3 tip = new Vector3((from + to) * 0.5f, top, 0f);
                board.Cut(tip, new Vector3(point, (to - from) * 0.5f, 0f)).Cut(tip, new Vector3(-point, (to - from) * 0.5f, 0f));
                ring.Lay(board, In + 0.27f, t.Board, 1);
            }
            ring.Rail(t.Tier == Tier.Yggdrasil ? SpiralBand.Metal : t.Frame, 3, (-Merlon - 0.7f, Merlon + 0.7f), (In + 0.22f, In + 0.33f), (0.4f, 0.56f), 0.02f);
        }

        // Logs like the wall's; the three in the middle go on up to a point.
        private static void Palisade(RingWork ring, Timber t)
        {
            const int count = 6;
            const float thick = 0.25f;
            for (int i = 0; i < count; i++)
            {
                float turn = -Half + TowerRing.Section * (i + 0.5f) / count, out_ = In + thick;
                Vector3 foot = ring.At(turn, out_, -1f);
                if (Mathf.Abs(turn) > Merlon)
                {
                    ring.Shape.Log(foot, ring.At(turn, out_, ring.Shape.Vary(-0.03f, 0.03f)), thick, thick, t.Frame, 8);
                    continue;
                }
                float tip = High + 0.14f + ring.Shape.Vary(-0.05f, 0.05f);
                ring.Shape.Log(foot, ring.At(turn, out_, tip - 0.4f), thick, thick, t.Frame, 8);
                ring.Shape.Sweep(new[] { ring.At(turn, out_, tip - 0.4f), ring.At(turn, out_, tip) }, share => thick * (1f - share), t.Board, 8);
            }
            WoodRing.Hoop(ring, t, In + thick * 2f - 0.02f, -0.45f, 0.085f);
        }
    }
}
