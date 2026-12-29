using System;
using EliteBuildingPieces.Kit;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Castle
{
    /// <summary>
    /// What the castle's stone pieces share: the stones their cuts show, the snap corners of a wall 1 m thick (the game's
    /// own layout for its stone walls), the coping stones, and where a piece's weight sits for the game's support.
    /// </summary>
    public static class CastleStone
    {
        /// <summary>The paved stone floor (the 4 m one: tiles of a metre).</summary>
        public static readonly Look PavingLook = Look.Of("stone_floor", "stonefloor", "stonefloor_worn");

        /// <summary>The paved floor's side, 1 m high.</summary>
        public static readonly Swatch PavingSide = new Swatch(PavingLook, Rect.MinMaxRect(0.006f, 0.004f, 0.245f, 0.053f), false, 4f, 1f);

        /// <summary>A cut through the wall stone.</summary>
        public static readonly Swatch Face = Swatches.Stone;

        /// <summary>Snap points at both faces of a wall 1 m thick.</summary>
        public static void Snaps(Shape s, string place, float x, float y)
        {
            s.Snap(place, x, y, 0.5f);
            s.Snap(place, x, y, -0.5f);
        }

        /// <summary>A course of a wall without its upper and lower face, which other stones hide: its middle at the origin.</summary>
        public static Hewn Course(Hewn block, float wide, float high, float deep) =>
            block.Between(1, -0.42f, 0.42f).Scale(wide, high / 0.84f, deep);

        /// <summary>
        /// A coping stone along x round the origin, its underside at y 0: a rough slab falling from its ridge to all four
        /// sides, so rain runs off. Rough is how much of the stone's own lumps its top keeps.
        /// </summary>
        public static Hewn Coping(float length, float deep, float high, float rough = 0.8f)
        {
            const float slab = 0.3f;
            bool isLong = length > 1.4f;
            float x = length * 0.5f, z = deep * 0.5f, eaves = high * 0.45f;
            Hewn stone = (isLong ? Hewn.Long() : Hewn.Block()).Between(1, 0.5f - slab, 2f, Face);
            stone.Map(p => new Vector3(p.x * (isLong ? x : length), p.y < 0.5f ? (p.y - 0.5f + slab) / slab : 1f + (p.y - 0.5f) / slab * rough, p.z * deep));
            foreach (float side in isLong ? new[] { 1f, -1f } : new[] { 1f })
            {
                stone.Score(new Vector3(x * side, 0f, z), new Vector3(1f, 0f, -side));
                stone.Score(new Vector3(x * side, 0f, -z), new Vector3(1f, 0f, side));
            }
            if (isLong)
                stone.Score(Vector3.zero, new Vector3(0f, 0f, 1f));
            return stone.Map(p => new Vector3(p.x, p.y * Mathf.Lerp(eaves, high, Mathf.Min(x - Mathf.Abs(p.x), z - Mathf.Abs(p.z)) / z), p.z));
        }

        /// <summary>
        /// Where the piece's weight sits, in its own frame: the game measures how far a stone hangs from what holds it
        /// from here, and stone holds almost nothing sideways. In the piece's body, never on its lower edge, where the
        /// game would not see the piece it stands on.
        /// </summary>
        public static Action<GameObject> Weight(float x, float y, float z) =>
            piece => piece.GetComponent<WearNTear>().m_comOffset = new Vector3(x, y, z);
    }
}