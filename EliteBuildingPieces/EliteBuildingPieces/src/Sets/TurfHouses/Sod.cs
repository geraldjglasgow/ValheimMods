using EliteBuildingPieces.Kit;
using UnityEngine;

namespace EliteBuildingPieces.Sets.TurfHouses
{
    /// <summary>
    /// One leaning sod of a course: where its left and right edges stand at its foot and at its top, how far it stands out of the
    /// wall there, and how much of it shows its grassy side. Cut by hand, no two are alike; but those that a piece's ends cut
    /// through lie the same on every piece, so the rows run on from one piece to the next.
    /// </summary>
    public readonly struct Sod
    {
        /// <summary>How far out of the wall's nominal face the sods at a piece's ends stand.</summary>
        public const float Still = 0.036f;

        // Three sods a metre, so a piece's ends fall on the same place of the row.
        private const float Wide = 1f / 3f, Lean = 0.33f, Half = 1f, Uneven = 0.042f;
        private const int First = -5, Count = 10;

        private readonly float lowLeft, lowRight, topLeft, topRight, middle, tilt, nod;

        private Sod(Vector2 left, Vector2 right, float middle, float tilt, float nod, float grass)
        {
            (lowLeft, topLeft, lowRight, topRight) = (left.x, left.y, right.x, right.y);
            (this.middle, this.tilt, this.nod, Grass) = (middle, tilt, nod, grass);
        }

        public bool LeansRight => topLeft > lowLeft;

        /// <summary>How wide its grassy edge is.</summary>
        public float Grass { get; }

        public float Edge(bool right, bool top) => right ? (top ? topRight : lowRight) : top ? topLeft : lowLeft;

        /// <summary>How far that corner stands out of the wall's nominal face: never behind it, or two walls that meet would leave a slit.</summary>
        public float Out(bool right, bool top) => middle + (right ? tilt : -tilt) + (top ? nod : -nod);

        /// <summary>A row along a wall 2 m wide, leaning right in the even courses and left in the odd ones.</summary>
        public static Sod[] Row(Shape s, int course)
        {
            float lean = course % 2 == 0 ? Lean : -Lean;
            Sod[] row = new Sod[Count];
            Vector2 left = Between(s, First, lean);
            for (int i = 0; i < Count; i++)
            {
                Vector2 right = Between(s, First + i + 1, lean);
                row[i] = Fixed(First + i, lean) ? new Sod(left, right, Still, 0f, 0f, 0.036f)
                    : new Sod(left, right, s.Vary(0.036f, 0.058f), s.Vary(-0.018f, 0.018f), s.Vary(-0.012f, 0.012f), s.Vary(0.022f, 0.05f));
                left = right;
            }
            return row;
        }

        // The line between two sods at its foot (x) and its top (y).
        private static Vector2 Between(Shape s, int number, float lean)
        {
            float x = number * Wide, uneven = Fixed(number - 1, lean) || Fixed(number, lean) ? 0f : Uneven;
            return new Vector2(x - lean * 0.5f + s.Vary(-uneven, uneven), x + lean * 0.5f + s.Vary(-uneven, uneven));
        }

        // A piece's end cuts through the sod, or it lies past it.
        private static bool Fixed(int number, float lean)
        {
            float reach = Mathf.Abs(lean) * 0.5f;
            return number * Wide - reach < 0.01f - Half || (number + 1) * Wide + reach > Half - 0.01f;
        }
    }
}
