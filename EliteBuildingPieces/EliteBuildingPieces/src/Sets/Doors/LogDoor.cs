using EliteBuildingPieces.Kit;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Doors
{
    /// <summary>
    /// The small core wood door, the palisade doors' little brother: thin logs laid level between two upright ones, hung
    /// between two whole logs. Bronze collars hold it to its post.
    /// </summary>
    public static class LogDoor
    {
        private const float Post = 0.155f, Inside = 1f - Post * 2f, Upright = 0.085f, Lay = 0.125f;

        public static void Build(Shape s, Timber t, DoorPlan plan)
        {
            const float lintel = 0.86f, sill = -0.93f;
            foreach (float side in new[] { 1f, -1f })
                s.Log(new Vector3(side * (1f - Post), DoorPlan.Foot, 0f), new Vector3(side * (1f - Post), plan.Head, 0f), Post, Post * 0.96f, t.Frame, 10);
            s.Log(new Vector3(-Inside - 0.05f, lintel + 0.07f, 0f), new Vector3(Inside + 0.05f, lintel + 0.07f, 0f), 0.075f, 0.075f, t.Frame, 8);
            s.Box(Frame.At(0f, (sill + DoorPlan.Foot) * 0.5f, 0f), new Vector3(Inside * 2f + 0.1f, sill - DoorPlan.Foot, 0.24f), t.Board, 0, 0.015f);
            plan.Solid(s, Inside, lintel, Post * 2f);
            // The logs are round: the leaf's ends stand a little in the hollow between them.
            const float hinge = Inside + 0.015f;
            plan.Hang(s, hinge, leaf => Leaf(leaf, t, plan.LeafWide(hinge), sill - DoorPlan.Lap, lintel + 0.02f));
            plan.Snaps(s, 0f);
        }

        // In the hinge's frame: the leaf hangs toward -x.
        private static void Leaf(Shape s, Timber t, float wide, float bottom, float top)
        {
            foreach (float x in new[] { -Upright, Upright - wide })
                s.Log(new Vector3(x, bottom, 0f), new Vector3(x, top, 0f), Upright, Upright, t.Frame, 8);
            int logs = Mathf.RoundToInt((top - bottom) / (Lay * 1.8f));
            float step = (top - bottom - Lay * 2f) / (logs - 1);
            for (int i = 0; i < logs; i++)
            {
                float y = bottom + Lay + step * i, thick = Lay + s.Vary(-0.006f, 0.004f);
                Vector3 left = new Vector3(Upright * 1.2f - wide, y, 0f), right = new Vector3(-Upright * 1.2f, y, 0f);
                bool turned = i % 2 == 0;
                s.Log(turned ? left : right, turned ? right : left, thick, thick * 0.94f, t.Frame, 8);
            }
            foreach (float y in new[] { bottom + 0.27f, top - 0.27f })
                Collar(s, t, y);
            foreach (int side in new[] { 1, -1 })
                LeafIron.Ring(s, t.Iron, Upright - wide, 0f, 0.075f, Upright - 0.006f, side);
            DoorPlan.LeafSolid(s, wide, bottom, top, Lay * 2f);
        }

        // A band beaten round the upright log, and its tongue over the logs beside it on both sides.
        private static void Collar(Shape s, Timber t, float y)
        {
            const float high = 0.09f, round = Upright + 0.014f;
            s.Lathe(Frame.At(-Upright, y - high * 0.5f, 0f), new[] { new Vector2(Upright, 0f), new Vector2(round, 0f), new Vector2(round, high), new Vector2(Upright, high) }, t.Iron, 10);
            foreach (int side in new[] { 1, -1 })
            {
                s.Box(Frame.At(-0.3f, y, side * (Lay + 0.002f)), new Vector3(0.36f, high * 0.8f, 0.03f), t.Iron, 0, 0.008f);
                foreach (float x in new[] { -0.24f, -0.42f })
                    LeafIron.Stud(s, t.Iron, x, y, 0.022f, Lay + 0.017f, side);
            }
        }
    }
}
