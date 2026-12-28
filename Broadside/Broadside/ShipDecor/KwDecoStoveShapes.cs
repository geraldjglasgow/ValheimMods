using System.Collections.Generic;
using UnityEngine;

namespace Broadside
{
    /// <summary>
    /// The galley stove (kit axes, metres; its door forward; <see cref="KwDecoGalley"/>): an iron stove on short legs standing
    /// in a box of bricks laid on a timber tray, so no fire comes near the deck; a hob with two ring lids and a pot, a rail over
    /// it that the food hangs from while it cooks (<see cref="RailHeight"/>, the game's cooking slots along it), and a flue up
    /// its back. Behind its door's bars the coals glow while there is wood in it (the node <see cref="Fire"/>, shown by the
    /// game's cooking station).
    /// </summary>
    public static class KwDecoStoveShapes
    {
        public const string Fire = KwDockFire.PointName;

        /// <summary>The rail the food hangs from: its height, and how far each slot stands from the next along it.</summary>
        public const float RailHeight = 1.36f, SlotPitch = 0.21f;

        private const KwDecoLook Iron = KwDecoLook.Iron, Dark = KwDecoLook.DarkWood;
        private const float Tray = 0.07f, Hearth = 0.14f, Hob = 0.76f;
        private static readonly float[] Sides = { -1f, 1f };
        private static readonly Vector3 Fore = new Vector3(1f, 0f, 0f), Left = new Vector3(0f, 1f, 0f), Up = new Vector3(0f, 0f, 1f);

        private static Vector2 P(float radius, float height) => new Vector2(radius, height);

        public static void Stove(KwDecoDraft d)
        {
            Bricks(d);
            Body(d);
            Door(d);
            Top(d);
            Flue(d);
            Rail(d);
            d.In(Fire, new Vector3(0.22f, 0f, 0.33f));
            d[KwDecoLook.Ember].Box(new Vector3(0.255f, -0.17f, 0.31f), new Vector3(0.268f, 0.17f, 0.44f), 0.002f);
            d.In(KwDecoDraft.Body);
            d.Solid(new Vector3(-0.46f, -0.6f, 0f), new Vector3(0.44f, 0.6f, Hob));
            d.Soft(new Vector3(0.44f, -0.3f, 0.15f), new Vector3(0.5f, 0.3f, 0.62f), "add_fuel");
            d.Soft(new Vector3(-0.3f, -0.5f, Hob), new Vector3(0.44f, 0.5f, 1.5f), "add_food");
        }

        // A timber tray, a floor of bricks in it, and a wall of bricks round the back and sides, each course laid off the last.
        private static void Bricks(KwDecoDraft d)
        {
            d[Dark].Box(new Vector3(-0.48f, -0.62f, 0f), new Vector3(0.5f, 0.62f, Tray), 0.012f);
            foreach (float s in Sides)
                d[Iron].Box(new Vector3(0.496f, s * 0.5f - 0.03f, 0.008f), new Vector3(0.506f, s * 0.5f + 0.03f, Tray + 0.004f), 0.002f);
            for (int row = 0; row < 5; row++)
                Course(d, new Vector3(-0.375f + row * 0.19f, -0.6f, (Tray + Hearth) / 2f), Left, 1.2f, 0.176f, Hearth - Tray, row);
            for (int course = 0; course < 4; course++)
            {
                float z = Hearth + 0.044f + course * 0.088f;
                Course(d, new Vector3(-0.42f, -0.6f, z), Left, 1.2f, 0.1f, 0.08f, course);
                foreach (float s in Sides)
                    Course(d, new Vector3(-0.36f, s * 0.55f, z), Fore, course == 3 ? 0.6f : 0.8f, 0.1f, 0.08f, course + 1);
            }
        }

        // A row of bricks from a point along a way, starting with a half one in every other row, mortar left between them.
        private static void Course(KwDecoDraft d, Vector3 from, Vector3 way, float length, float deep, float high, int row)
        {
            const float brick = 0.2f, joint = 0.01f;
            for (float at = row % 2 == 0 ? 0f : -brick / 2f; at < length - 0.02f; at += brick)
            {
                float a = Mathf.Max(0f, at) + joint / 2f, c = Mathf.Min(length, at + brick) - joint / 2f;
                if (c - a > 0.02f)
                    d[KwDecoLook.Brick].Beam(from + way * a, from + way * c, deep - joint, high - joint * 0.6f, Up, 0f);
            }
        }

        // The iron box on four bent legs, banded at its corners.
        private static void Body(KwDecoDraft d)
        {
            d[Iron].Box(new Vector3(-0.28f, -0.4f, 0.24f), new Vector3(0.28f, 0.4f, 0.7f), 0.012f);
            foreach (float s in Sides)
            {
                foreach (float x in Sides)
                {
                    d[Iron].Beam(new Vector3(x * 0.27f, s * 0.36f, Hearth), new Vector3(x * 0.23f, s * 0.34f, 0.26f), 0.05f, 0.05f, Left, 0.01f);
                    d[Iron].Box(new Vector3(x * 0.27f - 0.02f, s * 0.39f - 0.02f, 0.24f), new Vector3(x * 0.27f + 0.02f, s * 0.39f + 0.02f, 0.7f), 0.006f);
                }
                for (int i = 0; i < 4; i++)
                    d[Iron].Rod(new Vector3(-0.2f + i * 0.13f, s * 0.4f, 0.66f), new Vector3(-0.2f + i * 0.13f, s * 0.412f, 0.66f), 0.012f, 6, 0.006f);
            }
        }

        // The door's frame round the coals: bars across them, two hinges, a latch; the ash drawer under it.
        private static void Door(KwDecoDraft d)
        {
            foreach (float s in Sides)
            {
                d[Iron].Box(new Vector3(0.276f, s * 0.21f - 0.035f, 0.275f), new Vector3(0.302f, s * 0.21f + 0.035f, 0.6f), 0.006f);
                d[Iron].Rod(new Vector3(0.296f, 0.255f, 0.44f + s * 0.09f), new Vector3(0.296f, 0.33f, 0.44f + s * 0.09f), 0.015f, 6);
            }
            d[Iron].Box(new Vector3(0.276f, -0.2f, 0.45f), new Vector3(0.302f, 0.2f, 0.6f), 0.006f);
            d[Iron].Box(new Vector3(0.276f, -0.2f, 0.265f), new Vector3(0.302f, 0.2f, 0.305f), 0.006f);
            d[KwDecoLook.Coal].Box(new Vector3(0.279f, -0.176f, 0.303f), new Vector3(0.283f, 0.176f, 0.452f), 0.001f);
            for (int i = 0; i < 7; i++)
                d[Iron].Rod(new Vector3(0.292f, -0.15f + i * 0.05f, 0.3f), new Vector3(0.292f, -0.15f + i * 0.05f, 0.455f), 0.008f, 5);
            d[Iron].Ring(new Vector3(0.315f, 0f, 0.53f), Fore, 0.045f, 0.007f, 14, 4);
            d[Iron].Rod(new Vector3(0.3f, 0f, 0.53f), new Vector3(0.318f, 0f, 0.53f), 0.016f, 7);
            d[KwDecoLook.Bronze].Tube(new List<Vector3> { new Vector3(0.3f, -0.225f, 0.42f), new Vector3(0.335f, -0.225f, 0.43f), new Vector3(0.345f, -0.225f, 0.48f) }, 0.009f, 5);
        }

        // The hob with two ring lids, a fiddle to keep pots on it, and a pot.
        private static void Top(KwDecoDraft d)
        {
            d[Iron].Box(new Vector3(-0.32f, -0.45f, 0.7f), new Vector3(0.32f, 0.45f, Hob - 0.02f), 0.01f);
            foreach (float s in Sides)
            {
                Vector3 lid = new Vector3(0.04f, s * 0.21f, Hob - 0.022f);
                d[Iron].Turned(lid, new[] { P(0.15f, 0f), P(0.15f, 0.008f), P(0.115f, 0.01f), P(0.112f, 0.005f), P(0.075f, 0.005f), P(0.072f, 0.01f), P(0.01f, 0.012f) }, 16);
                d[Iron].Rod(new Vector3(0.31f, s * 0.43f, 0.72f), new Vector3(0.31f, s * 0.43f, Hob + 0.05f), 0.01f, 6);
                d[Iron].Rod(new Vector3(-0.31f, s * 0.43f, Hob + 0.045f), new Vector3(0.315f, s * 0.43f, Hob + 0.045f), 0.008f, 6);
            }
            d[Iron].Rod(new Vector3(0.31f, -0.44f, Hob + 0.045f), new Vector3(0.31f, 0.44f, Hob + 0.045f), 0.008f, 6);
            Vector3 pot = new Vector3(0.03f, -0.21f, Hob - 0.012f);
            d[KwDecoLook.Copper].Turned(pot, new[] { P(0.1f, 0f), P(0.118f, 0.015f), P(0.12f, 0.13f), P(0.13f, 0.138f), P(0.122f, 0.146f), P(0.06f, 0.168f), P(0.016f, 0.175f), P(0.022f, 0.195f), P(0.008f, 0.205f) }, 14);
            foreach (float s in Sides)
                d[KwDecoLook.Copper].Ring(pot + new Vector3(0f, s * 0.13f, 0.11f), Fore, 0.026f, 0.006f, 10, 4);
        }

        // The flue up the back in two lengths, a collar at each joint, capped against the rain.
        private static void Flue(KwDecoDraft d)
        {
            Vector3 at = new Vector3(-0.21f, 0f, 0f);
            d[Iron].Turned(at, new[] { P(0.1f, 0.735f), P(0.1f, 0.755f), P(0.072f, 0.775f), P(0.07f, 1.3f), P(0.08f, 1.3f), P(0.08f, 1.34f), P(0.066f, 1.34f), P(0.064f, 1.78f) }, 12);
            for (int i = 0; i < 3; i++)
            {
                float a = (i * 120f + 30f) * Mathf.Deg2Rad;
                Vector3 way = new Vector3(Mathf.Cos(a), Mathf.Sin(a), 0f) * 0.058f;
                d[Iron].Rod(at + way + Up * 1.76f, at + way + Up * 1.84f, 0.007f, 5);
            }
            d[Iron].Turned(at, new[] { P(0.115f, 1.835f), P(0.118f, 1.842f), P(0.05f, 1.88f), P(0.008f, 1.9f) }, 12);
        }

        // The rail over the hob on two posts, a small hook where each piece of food hangs.
        private static void Rail(KwDecoDraft d)
        {
            foreach (float s in Sides)
            {
                d[Iron].Rod(new Vector3(0.04f, s * 0.46f, 0.72f), new Vector3(0.04f, s * 0.46f, RailHeight + 0.03f), 0.012f, 6);
                d[Iron].Turned(new Vector3(0.04f, s * 0.46f, RailHeight + 0.02f), new[] { P(0.012f, 0f), P(0.022f, 0.02f), P(0.004f, 0.045f) }, 7);
                d[Iron].Beam(new Vector3(0.04f, s * 0.45f, 0.73f), new Vector3(0.04f, s * 0.38f, 0.73f), 0.03f, 0.012f, Up, 0.003f);
            }
            d[Iron].Rod(new Vector3(0.04f, -0.46f, RailHeight), new Vector3(0.04f, 0.46f, RailHeight), 0.01f, 6);
            for (int i = 0; i < 4; i++)
                d[Iron].Ring(new Vector3(0.04f, Slot(i), RailHeight), Left, 0.017f, 0.004f, 8, 4);
        }

        /// <summary>Where slot i's food hangs along the rail (y).</summary>
        public static float Slot(int i) => (i - 1.5f) * SlotPitch;
    }
}
