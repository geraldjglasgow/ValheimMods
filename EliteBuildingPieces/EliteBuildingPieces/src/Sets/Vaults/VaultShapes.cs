using System.Linq;
using EliteBuildingPieces.Kit;
using EliteBuildingPieces.Sets.StoneBasics;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Vaults
{
    /// <summary>
    /// The four vault pieces, put together from ribs, webs and body: the barrel, the wall that closes its end, the cross vault
    /// and the half vault that leans on a wall. All on <see cref="VaultForm"/>'s measures, their pivot in the middle.
    /// </summary>
    public static class VaultShapes
    {
        private const float Half = VaultForm.Half, Low = VaultForm.Low, High = VaultForm.High, End = 1f;

        /// <summary>Half round over 4 m from wall to wall, 2 m long along z.</summary>
        public static void Barrel(Shape s, Mason m)
        {
            Bay bay = Bay.Whole(Frame.Identity, End);
            Round(s, m, bay);
            foreach (float side in new[] { 90f, -90f })
                Foot(s, m, Frame.Identity.TurnY(side).Move(0f, 0f, Half));
            VaultBody.Top(s, m, Half, End);
            VaultBoxes.Barrel(s);
            Snaps(s, "bottom", Low, new[] { Half, -Half }, new[] { End, -End });
            Snaps(s, "top", High, new[] { Half, 0f, -Half }, new[] { End, -End });
        }

        /// <summary>A quarter round over an aisle 2 m wide: it stands on the wall at +x and leans with its crown on the higher one at -x.</summary>
        public static void Leaning(Shape s, Mason m)
        {
            Round(s, m, Bay.Leaning(Frame.At(-End, 0f, 0f), End));
            Foot(s, m, Frame.Identity.TurnY(90f).Move(0f, 0f, End));
            VaultBody.Crown(s, m, Frame.At(0.01f - End, 0f, 0f).TurnY(90f), End * 2f);
            VaultBody.Top(s, m, End, End);
            VaultBoxes.Leaning(s);
            Snaps(s, "bottom", Low, new[] { End, -End }, new[] { End, -End });
            Snaps(s, "top", High, new[] { End, -End }, new[] { End, -End });
        }

        private static void Round(Shape s, Mason m, Bay bay)
        {
            VaultWebs.Round(s, m, bay);
            VaultRibs.Ends(s, m, bay);
            VaultFront.Lay(s, m, bay, 1f);
            VaultFront.Lay(s, m, bay, -1f);
        }

        // Where a vault stands on its wall: the frame's origin on the grid line, its -z toward the room.
        private static void Foot(Shape s, Mason m, Frame line)
        {
            VaultBody.Course(s, m, line, End * 2f);
            VaultBody.Side(s, m, line.TurnY(180f), End * 2f);
        }

        /// <summary>The vault over a bay of 4 m by 4 m that stands on its four corners.</summary>
        public static void Cross(Shape s, Mason m)
        {
            for (int i = 0; i < 4; i++)
            {
                Frame side = Frame.Identity.TurnY(90f * i);
                VaultWebs.Quarter(s, m, side);
                VaultBody.Springer(s, m, side.Move(Half, 0f, Half));
            }
            foreach (float turn in new[] { 0f, 90f })
            {
                Bay bay = Bay.Whole(Frame.Identity.TurnY(turn), Half);
                VaultRibs.Ends(s, m, bay);
                VaultFront.Lay(s, m, bay, 1f);
                VaultFront.Lay(s, m, bay, -1f);
            }
            VaultRibs.Groins(s, m);
            VaultBody.Top(s, m, Half, Half);
            VaultBoxes.Cross(s);
            Snaps(s, "bottom", Low, new[] { Half, -Half }, new[] { Half, -Half });
            Snaps(s, "top", High, new[] { Half, 0f, -Half }, new[] { Half, 0f, -Half });
        }

        private static void Snaps(Shape s, string place, float y, float[] across, float[] along)
        {
            foreach (float x in across)
            {
                foreach (float z in along)
                    s.Snap(place, x, y, z);
            }
        }

        /// <summary>
        /// The half round wall that closes a vault's end, as thick as its stone's walls and let a little into the underside. It
        /// stands on the wall below, under the vault.
        /// </summary>
        public static void EndWall(Shape s, Mason m)
        {
            foreach (float x in new[] { Half, 0f, -Half })
            {
                Ashlar.Snaps(s, m, "top", x, High);
                Ashlar.Snaps(s, m, "bottom", x, Low);
            }
            float deep = Ashlar.Deep(m) - 0.05f;
            float[] turns = Enumerable.Range(0, 9).Select(i => VaultForm.Start + (180f - 2f * VaultForm.Start) * (i + 0.5f) / 9f).Prepend(0f).Append(180f).ToArray();
            // Deeper than the joints in the underside, or light comes along them past the wall.
            float far = VaultForm.Web + (m.Sawn ? 0.03f : 0.065f);
            Saw[] saws = turns.Select(turn => Chord(turn, far)).ToArray();
            VaultBoxes.EndWall(s, Ashlar.BoxDeep(m));
            if (m.Sawn)
            {
                Ashlar.Courses(s, m, Frame.Identity, new Vector3(-1.8f, Low + 0.004f, deep * -0.5f), new Vector3(1.8f, Low + far, deep * 0.5f), saws);
                return;
            }
            Hewn wall = m.Slab().Scale(1f, 1f, deep);
            foreach (Saw saw in saws)
                wall.Cut(saw.At, saw.Off, m.Face);
            wall.Lay(s);
        }

        // A chord of the arch, this far from its middle.
        private static Saw Chord(float degrees, float far)
        {
            float a = degrees * Mathf.Deg2Rad;
            Vector3 way = new Vector3(Mathf.Cos(a), Mathf.Sin(a), 0f);
            return new Saw(way.x * far, Low + way.y * far, way);
        }
    }
}
