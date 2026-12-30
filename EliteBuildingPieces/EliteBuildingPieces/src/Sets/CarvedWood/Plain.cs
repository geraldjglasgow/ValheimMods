using EliteBuildingPieces.Kit;
using EliteBuildingPieces.Sets.CarvedWood.Carving;
using EliteBuildingPieces.Sets.WoodBasics;
using UnityEngine;

namespace EliteBuildingPieces.Sets.CarvedWood
{
    /// <summary>
    /// The timber the carving is cut into: each wood's 2 m pole and beam as thick as the game's own (or, in the woods the game
    /// has none in, as Wood Basics'), on its pivot, collider and snap points, and the ground that lies on its surface.
    /// Squared but for core wood, whose timbers are logs; Timberwood's are half as thick again as the others.
    /// </summary>
    public static class Plain
    {
        public const float Long = 2f;
        private const float Corner = 0.03f;

        // The wood pole's own material (named as Wood Basics does, with the worn one of a damaged pole).
        private static readonly Look pole = Look.Of("wood_pole2", "woodpole2", "woodpole2_worn");
        private static readonly Swatch poled = new Swatch(pole, Rect.MinMaxRect(0f, 0f, 1f, 1f), false, 2f, 0.5f, true);

        /// <summary>How thick its timbers are.</summary>
        public static float Thick(Timber t) => t.Tier == Tier.Timberwood ? 0.66f : t.Round ? 0.53f : 0.4f;

        /// <summary>The wood the relief stands on: not that of the ribbons, so they can be told from it from afar.</summary>
        public static Swatch Under(Timber t) => t.Tier == Tier.Wood ? poled : t.Tier == Tier.Timberwood || t.Tier == Tier.Yggdrasil ? t.Board : t.Frame;

        /// <summary>The wood of the ribbons.</summary>
        public static Swatch Relief(Timber t) => t.Tier == Tier.Timberwood ? Swatches.DarkTimber : t.Tier == Tier.Yggdrasil ? t.Frame : t.Board;

        /// <summary>The post, its middle at the origin: the timber, its collider and snap points.</summary>
        public static Ground Pole(Shape s, Timber t)
        {
            float half = Long * 0.5f;
            Ground ground = Timbered(s, t, Frame.Identity);
            s.Collider(Frame.Identity, t.Tier == Tier.Timberwood ? new Vector3(0.67f, Long, 0.66f) : new Vector3(0.4f, Long, 0.4f), true);
            s.Snap("top", 0f, half, 0f);
            s.Snap("bottom", 0f, -half, 0f);
            return ground;
        }

        // A timber along the frame's y and the ground round it.
        private static Ground Timbered(Shape s, Timber t, Frame at)
        {
            float thick = Thick(t);
            if (t.Round)
            {
                Vector3 up = at.Y * (Long * 0.5f);
                s.Log(at.Origin - up, at.Origin + up, thick * 0.5f, thick * 0.5f, t.Frame, 12);
                return Ground.Log(at, Long, thick * 0.5f);
            }
            Vector3 size = new Vector3(thick, Long, thick);
            s.Add(Joints.Edged(size, Corner), at, Under(t));
            return Ground.Post(at, Long, thick, Corner);
        }
    }
}