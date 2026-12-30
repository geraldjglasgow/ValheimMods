using System.Collections.Generic;
using System.Linq;
using EliteBuildingPieces.Kit;
using EliteBuildingPieces.Sets.CarvedWood.Carving;
using UnityEngine;

namespace EliteBuildingPieces.Sets.CarvedWood.Runes
{
    /// <summary>
    /// A serpent laid along the y of a ground, its tail below and its head on top, as on the runestones: a raised band with
    /// words cut right through it, so the wood under it is the floor of the runes. They are read up the band, their
    /// heads toward -x.
    /// </summary>
    public sealed class RuneBand
    {
        /// <summary>How far up its way the middle of the head is, from the middle of the way to its end.</summary>
        public const float Head = 0.77f;

        // Measured for half the way up the wood; but for the relief, which stays as it is, everything grows with it.
        private const float Half = 0.102f, Proud = 0.03f, Sunk = 0.015f, Slope = 0.016f, Tall = 0.133f, Stroke = 0.021f;
        private const float Tip = -0.905f, Tail = -0.667f, Neck = 0.603f;

        // The tail and the head: how far along, and half how wide.
        private static readonly Vector2[] tail = { new Vector2(Tip, 0.01f), new Vector2(-0.833f, 0.042f), new Vector2(-0.752f, 0.079f), new Vector2(Tail, Half) };
        private static readonly Vector2[] neck = { new Vector2(Neck, Half), new Vector2(0.659f, 0.079f) };
        private static readonly Vector2[] head = { new Vector2(0.627f, 0.067f), new Vector2(0.69f, 0.131f), new Vector2(0.754f, 0.133f), new Vector2(0.825f, 0.091f), new Vector2(0.881f, 0.067f), new Vector2(0.913f, 0.04f) };

        private readonly Shape shape;
        private readonly Ground ground;
        private readonly Swatch wood;
        private readonly Skin skin;
        private readonly Vector2 place;
        private readonly float size;

        public RuneBand(Shape shape, Ground ground, Swatch wood, float size)
        {
            (this.shape, this.ground, this.wood, this.size) = (shape, ground, wood, size);
            place = wood.Place((head[head.Length - 1].x - Tip) * size, Half * 2f * size, shape.Random);
            skin = Skinned(wood);
        }

        private Skin Skinned(Swatch swatch)
        {
            Vector2 reach = new Vector2(0.17f, 1f) * size;
            return new Skin(shape.Part(swatch.Look), ground, ground.Edges(reach * -1f, reach).Concat(ground.Folds(reach * -1f, reach)).ToList(), Sunk);
        }

        public void Carve(string words, Swatch eyes)
        {
            Length(tail, Proud, true);
            Length(new[] { tail[tail.Length - 1], neck[0] }, Proud, false);
            Length(neck, Proud, true);
            Length(head, Proud * 1.6f, true);
            Eyes(Skinned(eyes));
            Write(words);
        }

        // ---- The serpent's body: its back and its two sloping sides ----

        private void Length(Vector2[] line, float proud, bool back)
        {
            for (int i = 0; i + 1 < line.Length; i++)
            {
                (float y, float half, float next, float then) = (line[i].x, line[i].y, line[i + 1].x, line[i + 1].y);
                foreach (float side in new[] { 1f, -1f })
                {
                    Vector3 way = new Vector3(side * (proud + Sunk), 0f, Slope).normalized;
                    skin.Lay(At(side * half, y, -Sunk, way), At(side * Back(half), y, proud, way), At(side * Back(then), next, proud, way), At(side * then, next, -Sunk, way));
                }
                if (back)
                    skin.Lay(Top(Back(half), y, proud), Top(-Back(half), y, proud), Top(-Back(then), next, proud), Top(Back(then), next, proud));
            }
            Close(line[0], proud, -1f);
            Close(line[line.Length - 1], proud, 1f);
        }

        private static float Back(float half) => Mathf.Max(half - Slope, half * 0.4f);

        private void Close(Vector2 at, float proud, float way)
        {
            Vector3 on = new Vector3(0f, way, 0f);
            skin.Lay(At(at.y, at.x, -Sunk, on), At(Back(at.y), at.x, proud, on), At(-Back(at.y), at.x, proud, on), At(-at.y, at.x, -Sunk, on));
        }

        private Corner Top(float x, float y, float proud) => At(x, y, proud, new Vector3(0f, 0f, 1f));

        // In the band's own measure; the wood's picture goes straight through it.
        private Corner At(float x, float y, float up, Vector3 way) => new Corner(new Vector3(x * size, y * size, up), way, Map(wood, x, y));

        private Vector2 Map(Swatch swatch, float x, float y) =>
            swatch.At((y - Tip) * size, (x + Half) * size, new Vector2((head[head.Length - 1].x - Tip) * size, Half * 2f * size), place);

        // Two almonds, their points along the head.
        private void Eyes(Skin dark)
        {
            const float up = Proud * 1.6f;
            foreach (float side in new[] { 1f, -1f })
            {
                Vector2 middle = new Vector2(side * 0.065f, 0.738f);
                Vector2[] round = { new Vector2(0f, -0.041f), new Vector2(0.029f, 0f), new Vector2(0f, 0.041f), new Vector2(-0.029f, 0f) };
                for (int i = 0; i < 4; i++)
                {
                    Vector2 a = middle + round[i], b = middle + round[(i + 1) % 4], out_ = ((a + b) * 0.5f - middle).normalized;
                    Vector3 way = new Vector3(out_.x, out_.y, 0.8f).normalized;
                    dark.Lay(At(a.x, a.y, up - 0.004f, way), At(b.x, b.y, up - 0.004f, way), At(middle.x, middle.y, up + 0.02f, way));
                }
            }
        }

        // ---- The words ----

        private void Write(string words)
        {
            Rune[] runes = words.Select(Rune.Of).ToArray();
            float gap = (Neck - Tail - runes.Sum(r => r.Wide) * Tall) / runes.Length, y = Tail;
            foreach (Rune rune in runes)
            {
                float next = y + rune.Wide * Tall + gap;
                Cut(rune, y, next, y + gap * 0.5f);
                y = next;
            }
        }

        // The back of the band from one height to the next with a rune cut out of it: u runs up the band, v toward -x.
        private void Cut(Rune rune, float from, float to, float at)
        {
            Vector2 foot = new Vector2(at, Tall * -0.5f);
            Stroke[] strokes = rune.Strokes.Select(s => new Stroke(foot + s.A * Tall, foot + s.B * Tall)).ToArray();
            Stencil stencil = Stencil.Cut(new Vector2(from, -Back(Half)), new Vector2(to, Back(Half)), strokes, Stroke);
            foreach (Vector2[] face in stencil.Faces)
                skin.Lay(face.Select(p => Top(-p.y, p.x, Proud)).ToArray());
            foreach (Rim rim in stencil.Rims)
            {
                Vector3 way = new Vector3(-rim.Into.y, rim.Into.x, 0f);
                skin.Lay(At(-rim.A.y, rim.A.x, Proud, way), At(-rim.B.y, rim.B.x, Proud, way), At(-rim.B.y, rim.B.x, -Sunk, way), At(-rim.A.y, rim.A.x, -Sunk, way));
            }
        }
    }
}