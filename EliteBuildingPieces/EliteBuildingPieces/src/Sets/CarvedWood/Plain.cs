using System.Collections.Generic;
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

        /// <summary>How far the corners of the squared ones are taken off.</summary>
        public const float Corner = 0.03f;

        // The ground a log gives has its corners where the log has them.
        private const int LogSides = LogGround.Sides;

        // A beam is this much thinner than a post on every side: laid on one, their faces would lie in one plane and flicker.
        private const float Thinner = 0.004f;

        // The wood pole's own material (named as Wood Basics does, with the worn one of a damaged pole).
        private static readonly Look pole = Look.Of("wood_pole2", "woodpole2", "woodpole2_worn");
        private static readonly Swatch poled = new Swatch(pole, Rect.MinMaxRect(0f, 0f, 1f, 1f), false, 2f, 0.5f, true);

        // Bark on a squared block: the picture of a log's end is a disc with nothing in its corners, so its ends show the square
        // cut from the heart.
        private static readonly Swatch barked = new Swatch(Looks.Log, Rect.MinMaxRect(0.012f, 0.015f, 0.565f, 0.915f), true, 2.2f, 1.7f, false, Timber.Of(Tier.CoreWood).Board.End);

        /// <summary>How thick its timbers are.</summary>
        public static float Thick(Timber t) => t.Tier == Tier.Timberwood ? 0.66f : t.Round ? 0.53f : 0.4f;

        /// <summary>
        /// How far any timber of the wood reaches from its middle, the game's own with their trim and ours with their carving: what
        /// caps the end of one has to be thicker.
        /// </summary>
        public static float Reach(Timber t) => t.Tier == Tier.Timberwood ? 0.36f : t.Round ? 0.294f : t.Tier == Tier.Darkwood ? 0.247f : t.Tier == Tier.Yggdrasil ? 0.236f : 0.229f;

        /// <summary>The wood the relief stands on: not that of the ribbons, so they can be told from it from afar.</summary>
        public static Swatch Under(Timber t) => t.Tier == Tier.Wood ? poled : t.Round ? barked : t.Tier == Tier.Timberwood || t.Tier == Tier.Yggdrasil ? t.Board : t.Frame;

        /// <summary>The wood of the ribbons.</summary>
        public static Swatch Relief(Timber t) => t.Tier == Tier.Timberwood ? Swatches.DarkTimber : t.Tier == Tier.Yggdrasil ? t.Frame : t.Board;

        /// <summary>What binds it: border lines and bands of the ribbons' wood, or the dvergr's dark metal round Yggdrasil wood.</summary>
        public static Swatch Trim(Timber t) => t.Tier == Tier.Yggdrasil ? Dvergr.Metal : Relief(t);

        /// <summary>The post, its middle at the origin: the timber, its collider and snap points.</summary>
        public static Ground Pole(Shape s, Timber t)
        {
            float half = Long * 0.5f;
            Ground ground = Timbered(s, t, Frame.Identity, Thick(t));
            s.Collider(Frame.Identity, t.Tier == Tier.Timberwood ? new Vector3(0.67f, Long, 0.66f) : new Vector3(0.4f, Long, 0.4f), true);
            s.Snap("top", 0f, half, 0f);
            s.Snap("bottom", 0f, -half, 0f);
            return ground;
        }

        /// <summary>
        /// The level beam along x: its front, whose pattern runs along it with x down, and turned half round its back. A
        /// darkwood beam lies a quarter metre over its pivot, and a log has its snap points at its top and bottom.
        /// </summary>
        public static Ground[] Beam(Shape s, Timber t)
        {
            float half = Long * 0.5f, up = t.Tier == Tier.Darkwood ? 0.25f : 0f, wide = Thick(t) - Thinner * 2f, thick = t.Round ? 0.5f : t.Tier == Tier.Timberwood ? 0.6f : 0.4f;
            Frame middle = Frame.At(0f, up, 0f), along = middle.TurnZ(-90f), back = middle.TurnY(180f).TurnZ(-90f);
            Ground round = Timbered(s, t, along, wide);
            s.Collider(middle, new Vector3(Long, thick, thick), !t.Round);
            foreach (float x in new[] { half, -half })
            {
                if (t.Round)
                {
                    s.Snap("top", x, 0.25f, 0f);
                    s.Snap("bottom", x, -0.25f, 0f);
                }
                else
                {
                    s.Snap(t.Tier == Tier.Darkwood ? "end" : "edge", x, up, 0f);
                }
            }
            float deep = wide * -0.5f;
            return t.Round ? new[] { round, Ground.Log(back, Long, wide * 0.5f) } : new[] { Ground.Face(along.Move(0f, 0f, deep)), Ground.Face(back.Move(0f, 0f, deep)) };
        }

        // A timber along the frame's y and the ground round it.
        private static Ground Timbered(Shape s, Timber t, Frame at, float thick)
        {
            if (t.Round)
            {
                Log(s, t, at, Long, thick * 0.5f);
                return Ground.Log(at, Long, thick * 0.5f);
            }
            Vector3 size = new Vector3(thick, Long, thick);
            s.Add(Joints.Edged(size, Corner), at, Under(t));
            return Ground.Post(at, Long, thick, Corner);
        }

        /// <summary>
        /// A log along the frame's y. Its bark goes round one half and back round the other, so there is no seam to be seen on a
        /// post; its ends are dressed round as the game's are.
        /// </summary>
        public static void Log(Shape s, Timber t, Frame at, float length, float radius)
        {
            Vector2 size = new Vector2(length, 100f), place = new Vector2(t.Frame.Place(length, 0f, s.Random).x, s.Vary(0f, 0.4f));
            List<Vector3> low = new List<Vector3>(), high = new List<Vector3>();
            MeshPart part = s.Part(t.Frame.Look);
            int first = part.Points.Count;
            for (int i = 0; i <= LogSides; i++)
            {
                float a = i * 2f * Mathf.PI / LogSides, share = Mathf.Abs(1f - 2f * i / LogSides) * 55f;
                Vector3 way = new Vector3(Mathf.Sin(a), 0f, Mathf.Cos(a)), up = new Vector3(0f, length * 0.5f, 0f);
                part.Vertex(at.Point(way * radius - up), at.Way(way), t.Frame.At(0f, share, size, place));
                part.Vertex(at.Point(way * radius + up), at.Way(way), t.Frame.At(length, share, size, place));
            }
            for (int i = first; i + 3 < part.Points.Count; i += 2)
            {
                part.Triangle(i, i + 1, i + 3);
                part.Triangle(i, i + 3, i + 2);
            }
            Dressed(s, t, at.Move(0f, length * 0.5f, 0f), radius);
            Dressed(s, t, at.TurnX(180f).Move(0f, length * 0.5f, 0f), radius);
        }

        // A log's end: its rim taken off, its heart standing out a little.
        private static void Dressed(Shape s, Timber t, Frame end, float radius)
        {
            MeshPart part = s.Part(t.Frame.End.Look);
            Vector2 size = new Vector2(radius * 2f, radius * 2f);
            int first = part.Points.Count;
            for (int i = 0; i < LogSides; i++)
            {
                float a = i * 2f * Mathf.PI / LogSides;
                Vector3 way = new Vector3(Mathf.Sin(a), 0f, Mathf.Cos(a)) * radius;
                part.Vertex(end.Point(way), end.Way(new Vector3(way.x, radius * 3f, way.z)), t.Frame.End.At(way.x + radius, way.z + radius, size, Vector2.zero));
            }
            int heart = part.Vertex(end.Point(new Vector3(0f, radius * 0.18f, 0f)), end.Y, t.Frame.End.At(radius, radius, size, Vector2.zero));
            for (int i = 0; i < LogSides; i++)
                part.Triangle(first + i, first + (i + 1) % LogSides, heart);
        }
    }
}