using System.Collections.Generic;
using EliteBuildingPieces.Kit;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Roofing
{
    /// <summary>
    /// A stone roof seen from inside: flagstones on ribs for plain stone and marble, grausten's stepped vault; and the
    /// stones laid one after another over a ridge or a hip.
    /// </summary>
    public static class StoneDeck
    {
        /// <summary>The lower edges of the three decks at a tile's sides.</summary>
        public const float RoughEdge = -0.131f, SmoothEdge = Slab + 0.02f, VaultEdge = -0.095f;

        private const float Slab = -0.13f;
        private static readonly Vector3 across = new Vector3(1f, 0f, 0f), up = new Vector3(0f, 1f, 0f), outward = new Vector3(0f, 0f, 1f);

        // The game's grausten roof from below, from its side to its middle: how far from the middle, and how deep.
        private static readonly Vector2[] vault =
        {
            new Vector2(1f, -0.095f), new Vector2(0.985f, -0.11f), new Vector2(0.8f, -0.11f), new Vector2(0.8f, -0.27f), new Vector2(0.785f, -0.285f),
            new Vector2(0.52f, -0.285f), new Vector2(0.52f, -0.385f), new Vector2(0.505f, -0.4f),
        };

        /// <summary>Plain stone: the game's paved floor, its worn face down, on a rough rib.</summary>
        public static void Rough(RoofPlane p, Mason m)
        {
            int count = Mathf.Max(1, Mathf.RoundToInt(p.Length / 2.4f));
            float each = p.Length / count;
            for (int i = 0; i < count; i++)
            {
                float middle = p.Low + each * (i + 0.5f);
                Hewn floor = Hewn.From("stone_floor_2x2", "new/high", Looks.StoneFloor);
                if (p.Half < 1f)
                    floor.Between(0, -1f, p.Half * 2f - 1f, m.Face).Move(1f - p.Half, 0f, 0f);
                p.Lay(floor.Map(v => new Vector3(v.x, middle + v.z * each * 0.5f, RoofDeck.Top + (Slab - RoofDeck.Top) * (v.y + 0.5f))));
            }
            Ribs(p, m.Face);
        }

        /// <summary>Marble: four smooth slabs with a groove between them, on a rib.</summary>
        public static void Smooth(RoofPlane p, Swatch stone)
        {
            const float groove = 0.02f;
            for (float x = -p.Half; x < p.Half - 0.01f; x += 1f)
            {
                for (int i = 0; i < 2; i++)
                {
                    float low = p.Low + p.Length * 0.5f * i, high = low + p.Length * 0.5f, left = x, right = x + 1f;
                    Vector3[] outer = { new Vector3(left, low, Slab + groove), new Vector3(right, low, Slab + groove), new Vector3(right, high, Slab + groove), new Vector3(left, high, Slab + groove) };
                    Vector3[] inner = { new Vector3(left + groove, low + groove, Slab), new Vector3(right - groove, low + groove, Slab), new Vector3(right - groove, high - groove, Slab), new Vector3(left + groove, high - groove, Slab) };
                    p.Face(stone, outward * -1f, up, inner);
                    for (int k = 0; k < 4; k++)
                        p.Face(stone, (k == 0 ? up * -1f : k == 1 ? across : k == 2 ? up : across * -1f) - outward, k % 2 == 0 ? across : up, outer[k], outer[(k + 1) % 4], inner[(k + 1) % 4], inner[k]);
                }
            }
            RoofDeck.Rim(p, stone, Slab + groove, Slab + groove);
            Ribs(p, stone);
        }

        private static void Ribs(RoofPlane p, Swatch stone)
        {
            RoofDeck.Bar(p, stone, false, 0f, p.Low - p.Hair, p.High + p.Hair, 0.26f, -0.22f);
            if (!p.Peak)
                RoofDeck.Bar(p, stone, true, p.Purlin, -p.Half - p.Hair, p.Half + p.Hair, 0.3f, -0.26f);
        }

        /// <summary>Grausten: the game's own vault, carried up the slope.</summary>
        public static void Vault(RoofPlane p, Swatch stone)
        {
            foreach (float way in new[] { -1f, 1f })
            {
                for (int i = 0; i + 1 < vault.Length; i++)
                {
                    Vector2 a = Part(p, i), b = Part(p, i + 1);
                    p.Face(stone, new Vector3((a.y - b.y) * way, 0f, b.x - a.x), up, On(a, way, p.Low), On(b, way, p.Low), On(b, way, p.High), On(a, way, p.High));
                }
                p.Face(stone, across * way, up, On(Part(p, 0), way, p.Low), On(Part(p, 0), way, p.High), new Vector3(way * p.Half, p.High, RoofDeck.Top), new Vector3(way * p.Half, p.Low, RoofDeck.Top));
            }
            float deep = vault[vault.Length - 1].y, half = Part(p, vault.Length - 1).x;
            p.Face(stone, outward * -1f, up, new Vector3(-half, p.Low, deep), new Vector3(half, p.Low, deep), new Vector3(half, p.High, deep), new Vector3(-half, p.High, deep));
            foreach (float way in new[] { -1f, 1f })
            {
                if (way < 0f || !p.Peak)
                    Ends(p, stone, way);
            }
        }

        private static Vector2 Part(RoofPlane p, int i) => new Vector2(vault[i].x * p.Half, vault[i].y);

        private static Vector3 On(Vector2 v, float way, float u) => new Vector3(v.x * way, u, v.y);

        // The vault's outline closed at the foot or the head, in three steps.
        private static void Ends(RoofPlane p, Swatch stone, float way)
        {
            float u = way < 0f ? p.Low : p.High;
            foreach ((float half, float top, float bottom) in new[] { (1f, RoofDeck.Top, -0.103f), (0.795f, -0.103f, -0.278f), (0.515f, -0.278f, -0.393f) })
            {
                float x = half * p.Half;
                p.Face(stone, up * way, across, new Vector3(-x, u, bottom), new Vector3(x, u, bottom), new Vector3(x, u, top), new Vector3(-x, u, top));
            }
        }

        /// <summary>
        /// Stones leaning over the line, one after another, each over the head of the one before; so far out of the roof, their
        /// edges reaching so deep into the covering.
        /// </summary>
        public static void Blocks(RoofSpine spine, Swatch stone, float lift, float deep, float wide, float thick, float each, float uneven)
        {
            int count = Mathf.Max(1, Mathf.RoundToInt(spine.Length / each));
            float length = spine.Length / count;
            for (int i = 0; i < count; i++)
            {
                float more = spine.Shape.Vary(-uneven, uneven), crown = 0.055f + more, reach = wide + more;
                float low = spine.Height(reach, lift), foot = low + thick * 0.8f, top = spine.Height(crown, lift) + thick;
                Vector2[] outline = { new Vector2(-reach, low - deep), new Vector2(-reach, foot), new Vector2(-crown, top), new Vector2(crown, top), new Vector2(reach, foot), new Vector2(reach, low - deep) };
                spine.Carry(stone, i == 0 || i == count - 1 ? spine.Closed(outline) : outline, i * length - (i == 0 ? spine.Past : 0f), (i + 1) * length + (i == count - 1 ? spine.Past : 0f), 0.022f);
            }
        }
    }
}