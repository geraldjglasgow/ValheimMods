using System.Collections.Generic;
using EliteBuildingPieces.Kit;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Crystal
{
    /// <summary>
    /// What a skylight is made of, so that it goes with the roof of its material: the boards seen from inside, the curb round
    /// the window, its bars, and the covering below it (thatch, shakes, shingles, split logs, slates, tiles) with its own
    /// size and cut.
    /// </summary>
    public sealed class SkylightStuff
    {
        private const float LiftTop = 0.075f, LiftPoint = 0.2f;

        private static readonly Swatch thatch = new Swatch(Look.Of("wood_roof_45", "straw_roof", "straw_roof_worn"), Rect.MinMaxRect(0f, 0f, 1f, 1f), true, 2f, 2f, true);
        private static readonly Swatch roofSlab = new Swatch(Look.Of("piece_grausten_roof_45", "Grausten_RoofSlab_mat"), Rect.MinMaxRect(0f, 0f, 1f, 1f), true, 3.2f, 3.2f, true);

        private static readonly Dictionary<Tier, SkylightStuff> all = new Dictionary<Tier, SkylightStuff>
        {
            [Tier.Wood] = Wood(Tier.Wood, thatch, 1, 1, 0.1f, 0f),
            [Tier.Finewood] = Wood(Tier.Finewood, Timber.Of(Tier.Finewood).Board, 7, 3, 0.05f, 0f),
            [Tier.CoreWood] = Wood(Tier.CoreWood, Timber.Of(Tier.CoreWood).Frame, 10, 1, 0.11f, 0f),
            [Tier.Darkwood] = Wood(Tier.Darkwood, Swatches.DarkTimber, 4, 1, 0.06f, 0.3f),
            [Tier.Yggdrasil] = Wood(Tier.Yggdrasil, Timber.Of(Tier.Yggdrasil).Frame, 4, 2, 0.06f, 0.08f),
            [Tier.Ashwood] = Wood(Tier.Ashwood, Timber.Of(Tier.Ashwood).Frame, 5, 2, 0.07f, 0f),
            [Tier.Timberwood] = Wood(Tier.Timberwood, Swatches.TimberBoard, 4, 2, 0.06f, 0.24f),
            [Tier.Stone] = Masonry(Tier.Stone, Mason.Of(Tier.Stone).Face, 4, 2, 0.08f),
            [Tier.Marble] = Masonry(Tier.Marble, Mason.Of(Tier.Marble).Face, 3, 2, 0.06f),
            [Tier.Grausten] = Masonry(Tier.Grausten, roofSlab, 5, 2, 0.06f),
        };

        private readonly int columns;
        private readonly float tip;
        private readonly bool split;

        private SkylightStuff(Swatch deck, int boards, Swatch curb, Swatch beam, Swatch skin, Fretwork.Cut bars, (int Columns, int Courses, float Thick, float Tip, bool Split) cover)
        {
            (Deck, DeckBoards, Curb, Beam, Skin, Bars) = (deck, boards, curb, beam, skin, bars);
            (columns, Courses, Thick, tip, split) = cover;
        }

        public Swatch Deck { get; }
        public int DeckBoards { get; }
        public Swatch Curb { get; }
        public Swatch Beam { get; }
        public Swatch Skin { get; }
        public Fretwork.Cut Bars { get; }

        /// <summary>How many rows of the covering lie below the window, and how thick it is.</summary>
        public int Courses { get; }
        public float Thick { get; }

        public static SkylightStuff Of(Tier tier) => all[tier];

        private static SkylightStuff Wood(Tier tier, Swatch skin, int columns, int courses, float thick, float tip)
        {
            Timber t = Timber.Of(tier);
            Swatch wood = TimberCasing.Bars(t);
            return new SkylightStuff(t.Board, 4, wood, t.Round ? wood : t.Board, skin, new Fretwork.Cut(wood, 0.16f, 0.07f, 0.03f, 0.014f), (columns, courses, thick, tip, t.Round));
        }

        private static SkylightStuff Masonry(Tier tier, Swatch skin, int columns, int courses, float thick)
        {
            Mason m = Mason.Of(tier);
            return new SkylightStuff(m.Face, 2, m.Face, m.Face, skin, StoneCasing.Bars(m), (columns, courses, thick, 0f, false));
        }

        /// <summary>
        /// The covering below the window, from its upper edge down the slope to the eave, in the tile's frame (y up the slope,
        /// z out of it), lying higher toward the eave, as it laps over the tile below.
        /// </summary>
        public void Cover(Shape s, Frame tile, float top, float eave)
        {
            float each = (top - eave) / Courses, wide = 2f / columns;
            for (int row = 0; row < Courses; row++)
            {
                float foot = eave + each * row;
                for (int i = 0; i < columns; i++)
                {
                    float x = -1f + wide * (i + 0.5f), low = foot + (columns > 1 ? s.Vary(-0.02f, 0.02f) : 0f);
                    float Lift(float y) => Mathf.Lerp(LiftPoint, LiftTop, (y - eave) / (top - eave));
                    // An upper course lies on the heads of the one below.
                    float lap = row == Courses - 1 ? 0f : 0.05f;
                    Shingle(s, tile, x, wide, foot + each + lap, low, Lift(foot + each) - lap * 0.6f, Lift(foot) + (Courses > 1 ? 0.012f : 0f));
                }
            }
        }

        private void Shingle(Shape s, Frame tile, float x, float wide, float top, float low, float liftTop, float liftLow)
        {
            if (split)
            {
                float radius = wide * 0.53f;
                s.Log(tile.Point(new Vector3(x, low, liftLow - 0.05f)), tile.Point(new Vector3(x, top, liftTop - 0.005f)), radius, radius * 0.96f, Skin, 7);
                return;
            }
            float length = top - low, point = Mathf.Min(tip, length * 0.45f);
            Solid solid = TimberCasing.Plank(new Vector3(wide, length, Thick), 1, 0.012f);
            foreach (float side in point > 0f ? new[] { -1f, 1f } : new float[0])
                solid.Cut(new Vector3(0f, -length * 0.5f, 0f), new Vector3(side * point, -wide * 0.5f, 0f));
            float lean = Mathf.Atan2(liftLow - liftTop, length) * Mathf.Rad2Deg;
            s.Add(solid, tile.Move(x, (top + low) * 0.5f, (liftTop + liftLow) * 0.5f + s.Vary(-0.006f, 0.006f)).TurnX(-lean), Skin);
        }
    }
}
