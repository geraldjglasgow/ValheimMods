using System.Collections.Generic;
using EliteBuildingPieces.Kit;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Monuments
{
    /// <summary>What sets each boss statue apart from the next: a chain, roots, skulls, crystals.</summary>
    public static class Touches
    {
        /// <summary>An iron chain round a neck: an oval round this point with these half widths, hanging lower in front (toward -z).</summary>
        public static void Chain(Shape s, Vector3 middle, float half, float deep, float hang, int links)
        {
            Vector3[] path = new Vector3[links + 1];
            for (int i = 0; i <= links; i++)
            {
                float a = i * 2f * Mathf.PI / links, front = 0.5f - Mathf.Cos(a) * 0.5f;
                path[i] = middle + new Vector3(Mathf.Sin(a) * half, hang * front * front, Mathf.Cos(a) * deep);
            }
            for (int i = 0; i < links; i++)
                Link(s, Frame.Between(path[i], path[i + 1], new Vector3(0f, 1f, 0f)).TurnY(i % 2 * 90f), Vector3.Distance(path[i], path[i + 1]));
        }

        // One six-sided link along the frame's y, like the game's chain's.
        private static void Link(Shape s, Frame at, float length)
        {
            float tall = length * 0.72f, wide = length * 0.42f;
            Vector2[] round = { new Vector2(0f, tall), new Vector2(wide, tall * 0.5f), new Vector2(wide, tall * -0.5f), new Vector2(0f, -tall), new Vector2(-wide, tall * -0.5f), new Vector2(-wide, tall * 0.5f) };
            s.Sweep(System.Array.ConvertAll(round, p => at.Point(new Vector3(p.x, p.y, 0f))), _ => length * 0.17f, Rock.IronRound, 4, true);
        }

        /// <summary>Roots from the pillar's foot over the plinth's cap and down its sides to the ground.</summary>
        public static void Roots(Shape s)
        {
            foreach (float start in new[] { 20f, 78f, 150f, 205f, 262f, 322f })
            {
                float turn = s.Vary(-22f, 22f), thick = s.Vary(0.055f, 0.08f);
                List<Vector3> path = new List<Vector3>
                {
                    Round(start, 0.22f, 1.1f, 0.2f), Round(start, 0.4f, 0.9f, 0.1f), Round(start + turn * 0.2f, 0.55f, 0.84f), Round(start + turn * 0.5f, 0.58f, 0.6f),
                    Round(start + turn * 0.8f, 0.52f, 0.4f), Round(start + turn, 0.63f, 0.22f), Round(start + turn * 1.1f, 0.72f, 0.05f), Round(start + turn * 1.4f, 0.92f, -0.08f),
                };
                s.Sweep(path, t => thick * (1f - 0.55f * t), Rock.Mossy, 6);
            }
        }

        // A point this far out from the middle of the square plinth, at an angle.
        private static Vector3 Round(float degrees, float half, float height, float back = 0f)
        {
            float a = degrees * Mathf.Deg2Rad, x = Mathf.Sin(a), z = Mathf.Cos(a);
            float out_ = half / Mathf.Max(Mathf.Abs(x), Mathf.Abs(z)) * 0.6f + half * 0.4f * 1.15f;
            return new Vector3(x * out_, height, z * out_ + back);
        }

        /// <summary>Three old skulls set into the plinth's front.</summary>
        public static void Skulls(Shape s)
        {
            for (int i = -1; i <= 1; i++)
            {
                Frame at = Frame.At(i * 0.29f, 0.24f + s.Vary(0f, 0.03f), -0.42f).TurnY(90f + s.Vary(-14f, 14f)).TurnZ(s.Vary(-8f, 4f));
                s.Borrow("Skull1", "fi_vil_combs_props_bone_skull", at, new Vector3(1.3f, 1.3f, 1.3f));
            }
        }

        /// <summary>Crystal shards standing round the bust on the plinth's cap.</summary>
        public static void Crystals(Shape s)
        {
            (float X, float Z, float Tall, float Lean)[] shards =
            {
                (-0.4f, -0.28f, 0.42f, 16f), (-0.45f, 0.02f, 0.62f, 11f), (-0.34f, 0.3f, 0.5f, 8f),
                (0.41f, -0.24f, 0.5f, -14f), (0.44f, 0.08f, 0.7f, -9f), (0.33f, 0.36f, 0.46f, -12f), (0.3f, -0.42f, 0.26f, -20f), (-0.24f, -0.44f, 0.22f, 18f),
            };
            foreach ((float x, float z, float tall, float lean) in shards)
                Shard(s, Frame.At(x, Plinth.Top - 0.06f, z).TurnZ(lean).TurnX(z * -30f).TurnY(s.Vary(0f, 60f)), tall, tall * 0.13f + 0.03f);
        }

        /// <summary>A six-sided crystal along the frame's y, coming to a skewed point.</summary>
        public static void Shard(Shape s, Frame at, float tall, float half)
        {
            Solid shard = Kit.Solid.Box(new Vector3(-half, 0f, -half), new Vector3(half, tall, half));
            for (int i = 0; i < 6; i++)
            {
                float a = i * Mathf.PI / 3f;
                Vector3 way = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a));
                shard.Cut(way * (half * 0.82f), way + new Vector3(0f, 0.06f, 0f));
                shard.Cut(way * (half * 0.8f) + new Vector3(0f, tall * (0.66f + 0.05f * (i % 3)), 0f), way + new Vector3(0f, 0.55f, 0f));
            }
            s.Add(shard, at, Swatches.Crystal);
        }
    }
}
