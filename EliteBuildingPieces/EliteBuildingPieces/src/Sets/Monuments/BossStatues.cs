using EliteBuildingPieces.Kit;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Monuments
{
    /// <summary>
    /// The boss statues: each boss's head, cut in stone from its own trophy, coming out of a rough pillar on the plinth,
    /// and one thing of its own (<see cref="Touches"/>). Each looks toward -z, in the stone of its land. Bosses whose
    /// heads the game cannot lend are built by hand (<see cref="CarvedQueen"/>, <see cref="CarvedKing"/>).
    /// </summary>
    public static class BossStatues
    {
        /// <summary>A stag's head with Eikthyr's own hard antlers, a chain round the neck (his trophy cannot be read).</summary>
        public static void Eikthyr(Shape s)
        {
            const float antler = 2.5f;
            Pillar(s, Rock.Face, 0.4f, 0.34f);
            Head(s, "TrophyDeer", "attach/model", new Vector3(0f, 0f, 1.2f), Frame.At(0f, 0.93f, 0.16f), 0.175f, "Deer 2", Rock.Face);
            foreach (float side in new[] { -1f, 1f })
            {
                Frame root = Frame.At(side * 0.06f, 1.68f, -0.05f).TurnZ(side * 16f).Move(side * 0.226f * antler, -0.03f * antler, -0.1f * antler);
                s.Borrow("HardAntler", "model", root, new Vector3(-side * antler, antler, antler));
            }
            Touches.Chain(s, new Vector3(0f, 1.24f, 0.19f), 0.4f, 0.38f, -0.2f, 26);
            Bust(s, 1.75f, 0.75f);
        }

        /// <summary>The Elder's hollow snout and broken antler, roots grown over the plinth.</summary>
        public static void Elder(Shape s)
        {
            Pillar(s, Rock.Standing, 0.36f, 0.43f);
            Frame head = Frame.At(0f, 1.72f, 0.36f).TurnX(16f);
            Head(s, "TrophyTheElder", "attach/head", new Vector3(-0.05f, 0.95f, 0.42f), head, 0.86f, "Elder_mat", Rock.Face);
            // The trophy's neck is open behind.
            Sculpt.Lump(s, head.Move(-0.17f, 0.3f, -0.05f), new Vector3(0.21f, 0.22f, 0.12f), Rock.Face, 8);
            // His eyes, where the trophy has its two small burning cubes.
            foreach (float side in new[] { -1f, 1f })
                s.Box(head.Move((side * 0.138f + 0.05f) * 0.86f, (0.899f - 0.95f) * 0.86f, (-0.548f - 0.42f) * 0.86f), new Vector3(0.11f, 0.11f, 0.11f), Rock.Pigment, 0, 0.015f);
            Touches.Roots(s);
            Bust(s, 2.2f, 0.85f);
        }

        /// <summary>Bonemass' face in its heap, skulls set into the plinth.</summary>
        public static void Bonemass(Shape s)
        {
            Pillar(s, Rock.Face, 0.42f, 0.3f);
            Frame at = Frame.At(0.04f, Plinth.Top - 0.05f + 1.27f * 0.44f, 0.04f);
            Likeness.Carve(s, "TrophyBonemass", "attach/model", at, new Vector3(0.44f, 0.44f, 0.44f), (material, min, max) =>
                (material == "Bonemass_mud" ? !InPillar(min, max) : EyeOrTooth(min, max)) ? Rock.Face : null);
            Touches.Skulls(s);
            Bust(s, 1.95f, 1.1f);
        }

        // The lumps of the heap that the pillar swallows whole.
        private static bool InPillar(Vector3 min, Vector3 max) => min.z > -0.3f && max.y < 0.9f && min.y > -0.8f && Mathf.Abs(min.x + max.x) < 0.7f;

        // Of all his bones, only what makes the face.
        private static bool EyeOrTooth(Vector3 min, Vector3 max) =>
            min.z < -0.35f && max.y < 0.57f && max.x - min.x < 0.3f && Mathf.Abs(min.x + max.x) < 1.1f;

        /// <summary>Moder's horned head among crystals.</summary>
        public static void Moder(Shape s)
        {
            Pillar(s, Rock.Face, 0.42f, 0.4f);
            Head(s, "TrophyDragonQueen", "attach/default", new Vector3(0f, -0.2f, -0.35f), Frame.At(0f, 1.5f, 0.24f).TurnY(180f).TurnX(-14f), 0.58f, "DragonQueen_mat", Rock.Face);
            Touches.Crystals(s);
            Bust(s, 1.95f, 0.75f);
        }

        /// <summary>Yagluth's skull, his crown of swords in iron.</summary>
        public static void Yagluth(Shape s)
        {
            Pillar(s, Rock.Face, 0.42f, 0.27f);
            Frame at = Frame.At(0f, 1.3f, 0.12f).TurnY(180f).TurnX(-16f).Move(0f, -3.4f * 0.4f, -3.1f * 0.4f);
            Likeness.Carve(s, "TrophyGoblinKing", "attach/default", at, new Vector3(0.4f, 0.4f, 0.4f),
                (_, min, max) => max.y > 4.3f && max.x - min.x < 3f ? Swatches.Iron : Rock.Face);
            Bust(s, 2f, 0.9f);
        }

        /// <summary>The Queen's head and raised claws in black marble.</summary>
        public static void Queen(Shape s)
        {
            Pillar(s, Rock.BlackMarble, 0.42f, 0.27f, Rock.BlackMarble);
            CarvedQueen.Head(s);
            Bust(s, 1.75f, 0.95f);
        }

        /// <summary>Fader's horned skull in grausten.</summary>
        public static void Fader(Shape s)
        {
            Pillar(s, Rock.Grausten, 0.42f, 0.42f, Rock.Grausten);
            Head(s, "TrophyFader", "attach/default", new Vector3(0f, 0.8f, 0f), Frame.At(0f, 1.6f, 0.26f).TurnY(180f).TurnX(-32f), 0.33f, "Fader_Mat", Rock.Grausten);
            Bust(s, 2f, 0.85f);
        }

        /// <summary>The Frozen King's empty hood, chained, in the stone of the Jotun statues.</summary>
        public static void King(Shape s)
        {
            Plinth.Build(s, Rock.Jotun);
            CarvedKing.Bust(s);
            Touches.Chain(s, new Vector3(0f, 1.05f, 0.05f), 0.55f, 0.47f, -0.12f, 32);
            Bust(s, 2.1f, 1f);
        }

        // The plinth and the rough pillar a head grows out of (the game's boss stone, plain, its flat side to the front),
        // this wide to each side and its height as a share of the boss stone's.
        private static void Pillar(Shape s, Swatch rock, float wide, float tall, Swatch plinth = null)
        {
            Plinth.Build(s, plinth ?? Rock.Standing);
            Likeness.Carve(s, "BossStone_Eikthyr", "Model", Frame.At(0f, Plinth.Top - 0.04f + 0.126f * tall, 0.22f), new Vector3(wide, tall, 0.46f),
                (material, _, _) => material == "bossstone_eikthyr" ? rock : null);
        }

        // A trophy's mesh in stone: this point of it (its own axes) at the frame, only what wears this material.
        private static void Head(Shape s, string trophy, string child, Vector3 point, Frame at, float scale, string material, Swatch rock) =>
            Likeness.Carve(s, trophy, child, at.Move(-point.x * scale, -point.y * scale, -point.z * scale), new Vector3(scale, scale, scale),
                (worn, _, _) => worn == material ? rock : null);

        // The bust's collider, up to this height and this wide.
        private static void Bust(Shape s, float top, float wide) =>
            s.Collider(Frame.At(0f, (Plinth.Top + top) * 0.5f, -0.02f), new Vector3(wide, top - Plinth.Top, 1f));
    }
}
