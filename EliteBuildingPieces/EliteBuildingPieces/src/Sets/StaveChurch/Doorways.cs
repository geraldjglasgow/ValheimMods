using EliteBuildingPieces.Kit;
using EliteBuildingPieces.Sets.CarvedWood;
using EliteBuildingPieces.Sets.CarvedWood.Carving;
using EliteBuildingPieces.Sets.WoodBasics;
using UnityEngine;

namespace EliteBuildingPieces.Sets.StaveChurch
{
    /// <summary>
    /// The carved doorway of a stave church: heavy planks round an opening 2 m square for a small door, on the door's own frame, with a low
    /// gable over it. It is deeper than any wall and swallows half a metre of those beside and above it, so it goes into a
    /// wall on the 2 m grid without a gap. The front (-z) is covered with beasts (<see cref="DoorBeasts"/>), the back has mouldings.
    /// </summary>
    public static class Doorways
    {
        private const float Foot = -1f, Lintel = 1f, Shoulder = 1.49f, Top = 2.1f;

        // The plank over the opening comes down this far over the door's head, so no light shows between them.
        private const float Down = 0.015f;

        // The opening's edge stands a hair before the door's; the outer edge half a metre past it.
        private const float Inner = 0.985f, Outer = 1.52f, Plinth = 0.15f, Fall = (Top - Shoulder) / Outer;

        public static void Carved(Shape s, Timber t)
        {
            float deep = SkirtRoofs.Wall(t) + 0.1f;
            Planks(s, t, deep);
            Roofed(s, t, deep);
            foreach (float turn in new[] { 0f, 180f })
                Mouldings(s, t, Frame.Identity.TurnY(turn).Move(0f, 0f, -deep), turn > 0f);
            DoorBeasts.Carve(s, t, Frame.At(0f, 0f, -deep));
            Collide(s, deep);
            foreach (float x in new[] { 1f, -1f })
            {
                s.Snap("bottom", x, Foot, 0f);
                s.Snap("mid", x, Lintel, 0f);
                s.Snap("top", x, Lintel + 1f, 0f);
            }
        }

        // Two jambs on their plinths and the plank over them, sawn to the gable.
        private static void Planks(Shape s, Timber t, float deep)
        {
            float wide = Outer - Inner, middle = (Outer + Inner) * 0.5f;
            Vector3 jamb = new Vector3(wide, Lintel - Down * 2f - Foot, deep * 2f);
            foreach (float side in new[] { 1f, -1f })
            {
                s.Add(Solid.Box(jamb), Frame.At(side * middle, 0f, 0f), Plain.Under(t));
                // A hair off the floor, on which the walls beside it stand.
                const float off = 0.003f;
                Vector3 plinth = new Vector3(wide + 0.05f, Plinth - off, deep * 2f + 0.12f);
                s.Box(Frame.At(side * middle, Foot + (Plinth + off) * 0.5f, 0f), plinth, Galleries.Heavy(t), 0, 0.025f);
            }
            Solid head = Solid.Box(new Vector3(-Outer, Lintel - Down, -deep), new Vector3(Outer, Top, deep));
            foreach (float side in new[] { 1f, -1f })
                head.Cut(new Vector3(0f, Top, 0f), new Vector3(side * Fall, 1f, 0f));
            s.Add(head, Frame.Identity, Plain.Under(t), 0);
        }

        // Two boards on the gable that shed the rain, meeting over the middle.
        private static void Roofed(Shape s, Timber t, float deep)
        {
            const float thick = 0.09f, past = 0.09f;
            foreach (float side in new[] { 1f, -1f })
            {
                Vector3 high = new Vector3(0f, Top + thick * 0.3f, 0f), low = new Vector3(side * (Outer + past), Top + thick * 0.3f - Fall * (Outer + past), 0f), more = (high - low).normalized * 0.1f;
                Frame at = Frame.Between(low, high + more, new Vector3(0f, 0f, 1f));
                Solid board = Joints.Edged(new Vector3(thick, Vector3.Distance(low, high + more), deep * 2f + 0.2f), 0.02f);
                board.Cut(Joinery.Into(at, high - at.Origin), Joinery.Into(at, new Vector3(-side, 0f, 0f)));
                s.Add(board, at, Galleries.Heavy(t));
            }
        }

        // Raised lines along every edge of a side; the back has a second one inside them.
        private static void Mouldings(Shape s, Timber t, Frame face, bool plain)
        {
            Ribbon ribbon = new Ribbon { Swatch = Plain.Trim(t), Wide = 0.05f, Proud = 0.042f, Slope = 0.014f, Sunk = 0.01f };
            Ground wood = Ground.Face(face);
            foreach (float in_ in plain ? new[] { 0.028f, 0.14f } : new[] { 0.028f })
            {
                foreach (float side in new[] { 1f, -1f })
                {
                    float edge = side * (Outer - in_), inner = side * (Inner + in_ + 0.005f), lintel = Lintel + in_;
                    float shoulder = Shoulder - in_ - 0.03f + Fall * in_;
                    Vector2[] line = { new Vector2(inner, Foot + Plinth - 0.01f), new Vector2(inner, lintel), new Vector2(0f, lintel) };
                    Interlace.Cut(s, new Knot(new Strand(line, false)), wood, ribbon);
                    line = new[] { new Vector2(edge, Foot + Plinth - 0.01f), new Vector2(edge, shoulder), new Vector2(0f, Top - in_ * 1.1f - 0.03f) };
                    Interlace.Cut(s, new Knot(new Strand(line, false)), wood, ribbon);
                }
            }
        }

        private static void Collide(Shape s, float deep)
        {
            foreach (float side in new[] { 1f, -1f })
                s.Collider(Frame.At(side * (Outer + Inner) * 0.5f, (Foot + Lintel) * 0.5f, 0f), new Vector3(Outer - Inner, Lintel - Foot, deep * 2f), true);
            s.Collider(Frame.At(0f, (Lintel + Shoulder + 0.2f) * 0.5f, 0f), new Vector3(Outer * 2f, Shoulder + 0.2f - Lintel, deep * 2f), true);
        }
    }
}
