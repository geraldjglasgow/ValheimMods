using EliteBuildingPieces.Kit;
using TMPro;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Monuments
{
    /// <summary>
    /// The carved runestones: the game's own standing stones (its boss stones, plain) with their faces dressed flat, a
    /// serpent round the edge and the player's words inside it. The game's Sign does the words (kept in the ZDO, its
    /// author, word filter and wards); here its text is only moved onto the stone's face, reddened and given room.
    /// </summary>
    public static class Runestones
    {
        /// <summary>The game sign's child that holds its text; the kit keeps it.</summary>
        public const string TextRoot = "Canvas";

        // The game draws the sign's text at this scale: a font size of 1 is 5 cm.
        private const float TextScale = 0.05f;

        private static readonly Color Red = new Color(0.43f, 0.055f, 0.035f);

        // A stone's face: where it lies on the ground, how far it is dressed in front of the middle, how much it leans back.
        private static readonly Face Tall = new Face(Frame.Identity.TurnZ(1.5f).TurnX(2f), 0.21f, 2.5f);
        private static readonly Face Low = new Face(Frame.Identity.TurnZ(-2f).TurnX(1f), 0.145f, 4f);

        /// <summary>2.7 m tall, wider at the foot, sunk 0.2 m into what it stands on.</summary>
        public static void Runestone(Shape s)
        {
            Vector3 scale = new Vector3(0.36f, 0.58f, 0.5f);
            Likeness.Carve(s, "BossStone_Bonemass", "stone", Tall.Foot.Move(0f, -0.13f, 0f), scale, Only("bossstone_bonemass"), p =>
                Tall.Dress(new Vector3(p.x * Mathf.Lerp(1.12f, 0.94f, p.y / 2.7f), p.y, p.z), -0.1f, -0.13f));
            Serpent serpent = new Serpent(s, Tall.Plane, new[]
            {
                new Vector2(-0.12f, 0.33f), new Vector2(-0.3f, 0.29f), new Vector2(-0.47f, 0.36f), new Vector2(-0.535f, 0.62f), new Vector2(-0.53f, 1.05f),
                new Vector2(-0.46f, 1.5f), new Vector2(-0.38f, 1.86f), new Vector2(-0.23f, 2.17f), new Vector2(0.03f, 2.31f), new Vector2(0.26f, 2.17f),
                new Vector2(0.41f, 1.86f), new Vector2(0.51f, 1.5f), new Vector2(0.58f, 1.05f), new Vector2(0.56f, 0.62f), new Vector2(0.49f, 0.33f),
                new Vector2(0.3f, 0.19f), new Vector2(0.02f, 0.17f), new Vector2(-0.2f, 0.12f),
            }, 0.13f, 0.022f);
            serpent.Carve(Rock.Standing);
            serpent.Write("raisti stain tina ");
            s.Collider(Tall.Foot.Move(0f, 0.6f, 0f), new Vector3(1.24f, 1.3f, 0.44f));
            s.Collider(Tall.Foot.Move(0.02f, 1.75f, 0.02f), new Vector3(1.0f, 1.1f, 0.36f));
            s.Collider(Tall.Foot.Move(0f, 2.43f, 0.04f), new Vector3(0.6f, 0.36f, 0.24f));
            s.Snap("bottom", 0f, 0f, 0f);
        }

        /// <summary>1.2 m tall, for a crossing or a path's side: a few words.</summary>
        public static void Waystone(Shape s)
        {
            Vector3 scale = new Vector3(0.36f, 0.45f, 0.42f);
            Likeness.Carve(s, "BossStone_Eikthyr", "Model", Low.Foot.Move(0f, -0.093f, 0f), scale, Only("bossstone_eikthyr"), p =>
                Low.Dress(p, -0.05f, -0.093f));
            Serpent serpent = new Serpent(s, Low.Plane, new[]
            {
                new Vector2(-0.05f, 0.13f), new Vector2(-0.17f, 0.12f), new Vector2(-0.245f, 0.2f), new Vector2(-0.25f, 0.42f), new Vector2(-0.215f, 0.7f),
                new Vector2(-0.155f, 0.93f), new Vector2(0f, 1.03f), new Vector2(0.155f, 0.93f), new Vector2(0.215f, 0.7f), new Vector2(0.25f, 0.42f),
                new Vector2(0.235f, 0.2f), new Vector2(0.14f, 0.07f), new Vector2(-0.02f, 0.045f),
            }, 0.062f, 0.014f);
            serpent.Carve(Rock.Standing);
            s.Collider(Low.Foot.Move(0f, 0.45f, 0.03f), new Vector3(0.66f, 0.9f, 0.34f));
            s.Collider(Low.Foot.Move(0f, 1.02f, 0.03f), new Vector3(0.42f, 0.3f, 0.2f));
            s.Snap("bottom", 0f, 0f, 0f);
        }

        private static Likeness.Choice Only(string rock) => (material, _, _) => material == rock ? Rock.Standing : null;

        public static void WriteRunestone(GameObject stone) => Write(stone, Tall, new Vector2(0.01f, 1.17f), new Vector2(0.76f, 1.36f), 3f, StoneWords.LongText);

        public static void WriteWaystone(GameObject stone) => Write(stone, Low, new Vector2(0f, 0.52f), new Vector2(0.38f, 0.6f), 2.2f, StoneWords.ShortText);

        // The words' room on the face (its middle and size in metres), the largest letters and how many.
        private static void Write(GameObject stone, Face face, Vector2 middle, Vector2 room, float largest, int letters)
        {
            Sign sign = stone.GetComponent<Sign>();
            (sign.m_name, sign.m_characterLimit) = (stone.GetComponent<Piece>().m_name, letters);
            RectTransform canvas = (RectTransform)stone.transform.Find(TextRoot);
            Frame at = face.Plane.Move(middle.x, middle.y, -0.018f);
            canvas.localPosition = at.Origin;
            canvas.localRotation = at.Rotation;
            canvas.sizeDelta = room;
            TextMeshProUGUI text = sign.m_textWidget;
            RectTransform sheet = text.rectTransform;
            sheet.anchorMin = sheet.anchorMax = new Vector2(0.5f, 0.5f);
            sheet.anchoredPosition = Vector2.zero;
            sheet.sizeDelta = room / TextScale;
            (text.enableAutoSizing, text.fontSizeMin, text.fontSizeMax) = (true, 0.8f, largest);
            (text.color, text.alignment, text.overflowMode) = (Red, TextAlignmentOptions.Center, TextOverflowModes.Truncate);
        }

        /// <summary>The dressed front of a stone: a flat plane leaning back, in the frame of the stone's foot.</summary>
        private sealed class Face
        {
            private readonly float front, slope;

            public Face(Frame foot, float front, float back)
            {
                (Foot, this.front, slope) = (foot, front, Mathf.Tan(back * Mathf.Deg2Rad));
                Plane = foot.Move(0f, 0f, -front).TurnX(back);
            }

            public Frame Foot { get; }

            /// <summary>The plane's own frame: x across, y up it, the stone behind it.</summary>
            public Frame Plane { get; }

            /// <summary>Puts a point in front of <paramref name="behind"/> on the plane; the mesh's points lie this far above the foot.</summary>
            public Vector3 Dress(Vector3 p, float behind, float above) =>
                p.z < behind ? new Vector3(p.x, p.y, (p.y + above) * slope - front) : p;
        }
    }
}
