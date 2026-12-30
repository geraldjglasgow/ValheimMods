using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace EliteBuildingPieces.Sets.CarvedWood.Runes
{
    /// <summary>One straight cut of a rune, from a point to a point.</summary>
    public readonly struct Stroke
    {
        public Stroke(Vector2 a, Vector2 b)
        {
            (A, B) = (a, b);
        }

        public Vector2 A { get; }
        public Vector2 B { get; }
    }

    /// <summary>
    /// The runes of the younger futhark, long branch, that the set writes with: straight cuts in a cell as high as 1 and as wide
    /// as each rune needs. Named by the letters scholars write them with; a colon is the mark between two words. A branch starts
    /// a little inside its stave, or its square end would stand out on the stave's far side.
    /// </summary>
    public sealed class Rune
    {
        private static readonly Dictionary<char, Rune> all = new Dictionary<char, Rune>
        {
            ['a'] = new Rune(0.6f, 0.3f, 0f, 0.3f, 1f, 0.04f, 0.36f, 0.56f, 0.68f),
            ['i'] = new Rune(0.34f, 0.17f, 0f, 0.17f, 1f),
            ['k'] = new Rune(0.6f, 0.14f, 0f, 0.14f, 1f, 0.17f, 0.47f, 0.5f, 0.95f),
            ['l'] = new Rune(0.58f, 0.13f, 0f, 0.13f, 1f, 0.17f, 0.95f, 0.5f, 0.66f),
            ['m'] = new Rune(0.74f, 0.37f, 0f, 0.37f, 1f, 0.33f, 0.56f, 0.05f, 0.95f, 0.41f, 0.56f, 0.69f, 0.95f),
            ['n'] = new Rune(0.6f, 0.3f, 0f, 0.3f, 1f, 0.04f, 0.68f, 0.56f, 0.36f),
            ['r'] = new Rune(0.6f, 0.12f, 0f, 0.12f, 1f, 0.16f, 0.9f, 0.5f, 0.72f, 0.5f, 0.72f, 0.16f, 0.53f, 0.16f, 0.46f, 0.5f, 0.02f),
            ['s'] = new Rune(0.58f, 0.13f, 1f, 0.13f, 0.4f, 0.18f, 0.43f, 0.4f, 0.59f, 0.45f, 0.62f, 0.45f, 0f),
            ['t'] = new Rune(0.7f, 0.35f, 0f, 0.35f, 1f, 0.32f, 0.9f, 0.05f, 0.6f, 0.38f, 0.9f, 0.65f, 0.6f),
            ['u'] = new Rune(0.62f, 0.12f, 0f, 0.12f, 1f, 0.16f, 0.9f, 0.45f, 0.68f, 0.5f, 0.66f, 0.5f, 0f),
            ['\u00fe'] = new Rune(0.6f, 0.13f, 0f, 0.13f, 1f, 0.17f, 0.78f, 0.48f, 0.6f, 0.48f, 0.6f, 0.48f, 0.42f, 0.48f, 0.42f, 0.17f, 0.24f),
            [':'] = new Rune(0.3f, 0.15f, 0.22f, 0.15f, 0.34f, 0.15f, 0.66f, 0.15f, 0.78f),
        };

        private Rune(float wide, params float[] cuts)
        {
            Wide = wide;
            Strokes = Enumerable.Range(0, cuts.Length / 4).Select(i => new Stroke(new Vector2(cuts[i * 4], cuts[i * 4 + 1]), new Vector2(cuts[i * 4 + 2], cuts[i * 4 + 3]))).ToArray();
        }

        public float Wide { get; }
        public IReadOnlyList<Stroke> Strokes { get; }

        public static Rune Of(char letter) => all[letter];
    }
}
