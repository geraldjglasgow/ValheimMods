using EliteBuildingPieces.Kit;
using EliteBuildingPieces.Sets.Darkwood;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Doors
{
    /// <summary>
    /// The shuttered windows of the tiers that had none. In wood it is the darkwood window's work in another timber, with
    /// hinges of the tier's metal; in stone a 2 m wall with a deep opening, closed by two banded shutters like the stone
    /// doors' leaves.
    /// </summary>
    public static class Shutters
    {
        private const float Open = 0.5f, Low = -0.34f, High = 0.62f, Off = 0.1f, Thick = 0.09f;

        /// <summary>1 m by 1 m, on the wood shutter's place.</summary>
        public static void Wooden(Shape s, Timber t)
        {
            DarkwoodWindow.Window(s, t);
            foreach (Shape shutter in s.Nodes)
            {
                float way = shutter.Name == Swing.Right ? -1f : 1f;
                foreach (int side in new[] { 1, -1 })
                {
                    foreach (float y in new[] { 0.24f, -0.24f })
                        LeafIron.Band(shutter, t.Iron, Mathf.Min(0f, way * 0.27f), Mathf.Max(0f, way * 0.27f), y, 0.055f, 0.06f, side);
                }
            }
        }

        /// <summary>2 m by 2 m, its middle at the origin, on the stone walls' snap points.</summary>
        public static void Stone(Shape s, Mason m)
        {
            float deep = StoneDoor.Deep(m), side = 1f - Open;
            foreach (float way in new[] { 1f, -1f })
            {
                StoneWork.Upright(s, m, way, 1f, side, Low, High, deep);
                s.Collider(Frame.At(way * (1f + Open) * 0.5f, 0f, 0f), new Vector3(side, 2f, deep));
            }
            Course(s, m, -1f, Low, deep);
            Course(s, m, High, 1f, deep);
            StoneWork.Slab(s, m, Frame.At(0f, Low - 0.005f, 0f), new Vector3(Open * 2f + 0.16f, 0.09f, deep + 0.14f));
            Shutter(s.Node(Swing.Right, Frame.At(Open - Off, 0f, 0f)), m);
            Shutter(s.Node("left_side", Frame.At(Off - Open, 0f, 0f).TurnY(180f)).Node(Swing.Left, Frame.Identity), m);
            StoneWork.Snaps(s, m, DoorPlan.Small);
        }

        // A row of stone right across, under or over the opening.
        private static void Course(Shape s, Mason m, float bottom, float top, float deep)
        {
            float high = top - bottom;
            Hewn stone = m.Sawn ? m.Sized(new Vector3(2f, high, deep)) : m.Long().Between(1, 0.5f - high, 2f, m.Face).Move(0f, high * 0.5f - 0.5f, 0f);
            stone.Lay(s, Frame.At(0f, (bottom + top) * 0.5f, 0f));
            s.Collider(Frame.At(0f, (bottom + top) * 0.5f, 0f), new Vector3(Open * 2f, high, deep));
        }

        // In the hinge's frame: the shutter reaches toward -x, to the window's middle.
        private static void Shutter(Shape s, Mason m)
        {
            float sunk = m.Sawn ? DoorPlan.Lap : 0.03f, left = Off - Open, right = Off + sunk, bottom = Low + 0.036f, top = High + DoorPlan.Lap;
            StoneDoor.Planks(s, m, left, right, bottom, top, Thick);
            foreach (int side in new[] { 1, -1 })
            {
                foreach (float y in new[] { bottom + 0.16f, top - 0.16f })
                    LeafIron.Band(s, m.Iron, left + 0.015f, right - 0.015f, y, 0.085f, Thick * 0.5f, side);
            }
            s.Collider(Frame.At((left + right) * 0.5f, (bottom + top) * 0.5f, 0f), new Vector3(right - left, top - bottom, Thick), true);
        }
    }
}
