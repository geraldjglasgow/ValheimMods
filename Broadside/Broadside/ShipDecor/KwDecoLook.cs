using UnityEngine;

namespace Broadside
{
    /// <summary>What a ship decoration's part is made of (<see cref="KwDecoLooks"/> has the materials, <see cref="KwDecoSwatch"/> how a face lies on each).</summary>
    public enum KwDecoLook
    {
        Planks, FineWood, DarkWood, Iron, Bronze, Silver, Gold, Copper, Leather, Hide, Canvas, Cloth, Carpet, Chart, Parchment, Wax, Rope, Brick, Glass, Ember, Water, Fish, Coal,
    }

    /// <summary>
    /// Where a look's faces lie on its texture, plain data: the part of the texture that is that stuff alone, how many metres
    /// the whole texture covers along the grain and across it, and which way the grain runs. A face larger than a part that
    /// cannot repeat is shrunk onto it. A look whose texture is nothing but noise or one colour repeats over all of it.
    /// </summary>
    public readonly struct KwDecoSwatch
    {
        private readonly Rect part;
        private readonly float along, across;
        private readonly bool upright, tiles;

        private KwDecoSwatch(Rect part, float along, float across, bool upright, bool tiles) =>
            (this.part, this.along, this.across, this.upright, this.tiles) = (part, along, across, upright, tiles);

        private static readonly Rect Whole = new Rect(0f, 0f, 1f, 1f);

        /// <summary>The swatch of a look (its texture as the game has it, looked at 2026-12-25).</summary>
        public static KwDecoSwatch Of(KwDecoLook look) => look switch
        {
            // the floor's own material scales its texture by (-0.56, 0.12); these undo it
            KwDecoLook.Planks => new KwDecoSwatch(Whole, 1.4f * 0.56f, 0.7f * 0.12f, false, true),
            KwDecoLook.FineWood => new KwDecoSwatch(Whole, 1.5f, 1.1f, true, true),
            KwDecoLook.DarkWood => new KwDecoSwatch(new Rect(0.47f, 0f, 0.5f, 1f), 1.2f, 0.9f, true, false),
            KwDecoLook.Rope => new KwDecoSwatch(Whole, 0.16f, 0.12f, false, true),
            KwDecoLook.Leather => new KwDecoSwatch(new Rect(0.36f, 0.36f, 0.22f, 0.26f), 1.2f, 1.2f, false, false),
            KwDecoLook.Hide => new KwDecoSwatch(new Rect(0.08f, 0.14f, 0.34f, 0.7f), 1.6f, 1f, false, false),
            KwDecoLook.Canvas => new KwDecoSwatch(Whole, 1.6f, 1.6f, true, true),
            KwDecoLook.Cloth => new KwDecoSwatch(new Rect(0.08f, 0.05f, 0.84f, 0.9f), 0.9f, 0.9f, true, false),
            KwDecoLook.Chart => new KwDecoSwatch(new Rect(0.035f, 0.63f, 0.49f, 0.345f), 1f, 1f, false, false),
            KwDecoLook.Parchment => new KwDecoSwatch(new Rect(0.04f, 0.93f, 0.4f, 0.04f), 1.5f, 1.5f, false, false),
            KwDecoLook.Wax => new KwDecoSwatch(new Rect(0.05f, 0.1f, 0.35f, 0.7f), 0.5f, 0.5f, true, false),
            KwDecoLook.Brick => new KwDecoSwatch(new Rect(0.6f, 0.32f, 0.36f, 0.36f), 1.4f, 1.4f, false, false),
            _ => new KwDecoSwatch(Whole, 0.6f, 0.6f, false, true),
        };

        /// <summary>A face's corner (metres along the grain and across it, from the face's low corner) on the texture.</summary>
        public Vector2 Map(Vector2 at, Vector2 size, int seed)
        {
            float a = 1f / along, c = 1f / across;
            Vector2 room = upright ? new Vector2(part.height, part.width) : new Vector2(part.width, part.height);
            if (!tiles)
                (a, c) = (Mathf.Min(a, room.x / Mathf.Max(size.x, 1e-4f)), Mathf.Min(c, room.y / Mathf.Max(size.y, 1e-4f)));
            Vector2 free = tiles ? Vector2.one : new Vector2(Mathf.Max(0f, room.x - size.x * a), Mathf.Max(0f, room.y - size.y * c));
            float u = at.x * a + free.x * Share(seed * 7 + 3), v = at.y * c + free.y * Share(seed * 13 + 5);
            return upright ? new Vector2(part.x + v, part.y + u) : new Vector2(part.x + u, part.y + v);
        }

        /// <summary>A corner of a face that wears the whole part as a picture, by its shares across and up it.</summary>
        public Vector2 Picture(float across, float up) => new Vector2(part.x + part.width * across, part.y + part.height * up);

        // An even spread of numbers from 0 to 1, the same for the same seed.
        private static float Share(int seed) => seed * 0.61803399f % 1f;
    }
}
