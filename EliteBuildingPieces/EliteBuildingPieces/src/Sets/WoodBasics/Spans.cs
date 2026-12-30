using System;
using EliteBuildingPieces.Kit;
using EliteBuildingPieces.Sets.Darkwood;
using EliteBuildingPieces.Sets.LogHouse;
using EliteBuildingPieces.Sets.Timberwood;
using UnityEngine;

namespace EliteBuildingPieces.Sets.WoodBasics
{
    /// <summary>
    /// A wall 4 m by 2 m and a floor 4 m by 4 m: each wood's own 2 m wall and floor, two and four times over, the game's
    /// where the game has them, so they look like the small ones side by side and meet them at every 2 m.
    /// </summary>
    public static class Spans
    {
        /// <summary>4 m wide and 2 m high, its middle at the origin.</summary>
        public static void Wall(Shape s, Timber t)
        {
            foreach (float x in new[] { -1f, 1f })
                Placed.At(s, new Vector3(x, 0f, 0f), one => Panel(one, t));
            foreach (float x in new[] { 2f, 0f, -2f })
            {
                s.Snap("top", x, 1f, 0f);
                s.Snap("bottom", x, -1f, 0f);
            }
        }

        /// <summary>4 m by 4 m, its middle at the origin.</summary>
        public static void Floor(Shape s, Timber t)
        {
            foreach (float x in new[] { -1f, 1f })
            {
                foreach (float z in new[] { -1f, 1f })
                    Placed.At(s, new Vector3(x, 0f, z), one => Tile(one, t));
            }
            foreach (float z in new[] { -2f, 0f, 2f })
            {
                foreach (float x in new[] { 2f, 0f, -2f })
                    s.Snap("corner", x, 0f, z);
            }
        }

        // The wood's 2 m by 2 m wall round the origin, its boxes and all.
        private static void Panel(Shape s, Timber t)
        {
            if (t.Tier == Tier.Wood)
                Game(s, "woodwall", "New/_Combined Mesh [high]", 0f, new Vector3(2f, 2f, 0.3f), 0f);
            else if (t.Tier == Tier.Ashwood)
                Game(s, "ashwood_wall_2x2", "New/default", -1f, new Vector3(2f, 2f, 0.3f), 0.05f);
            else if (t.Tier == Tier.Timberwood)
                Game(s, "stave_wall_2x2", "New/default", -1f, new Vector3(2f, 2f, 0.26f), 0f);
            else if (t.Tier == Tier.CoreWood)
                LogWalls.Wall(s);
            else if (t.Tier == Tier.Darkwood)
                DarkwoodWalls.Wall(s, t);
            else
                WoodWalls.Wall(s, t);
        }

        private static void Game(Shape s, string prefab, string child, float low, Vector3 box, float out_)
        {
            s.Borrow(prefab, child, Frame.At(0f, low, 0f), Vector3.one);
            s.Collider(Frame.At(0f, 0f, out_), box);
        }

        // The wood's 2 m by 2 m floor round the origin.
        private static void Tile(Shape s, Timber t)
        {
            if (t.Tier == Tier.Wood)
            {
                s.Borrow("wood_floor", "New/_Combined Mesh [high]", Frame.At(0f, -52.55f, 1f), Vector3.one);
                s.Collider(Frame.At(0f, 0.032f, 0f), new Vector3(2f, 0.13f, 2f), true);
            }
            else if (t.Tier == Tier.Ashwood)
            {
                AshFloor.Floor(s, t);
            }
            else if (t.Tier == Tier.CoreWood)
            {
                LogFloors.Large(s);
            }
            else if (t.Tier == Tier.Darkwood)
            {
                DarkwoodFloors.Floor(s, t);
            }
            else if (t.Tier == Tier.Timberwood)
            {
                TimberFloors.Large(s);
            }
            else
            {
                WoodFloors.Large(s, t);
            }
        }
    }
}
