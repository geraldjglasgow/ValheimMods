using System.Collections.Generic;
using EliteBuildingPieces.Kit;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Roofing
{
    /// <summary>
    /// Core wood: logs split down the middle, round side up in their bark, running down the slope; each row's ends lie on
    /// the logs of the row below. A whole log over the ridge, another in the valley, logs for rafters.
    /// </summary>
    public sealed class SplitLogCover : RoofCover
    {
        private const float Apart = 0.4f, High = 0.17f, Foot = 0.115f, Head = 0.03f;
        private const int Parts = 6;
        private static readonly Timber timber = Timber.Of(Tier.CoreWood);

        public override float Highest => Foot + High + 0.015f;
        protected override (int Low, int Mid, int Steep) Rows => (2, 2, 4);
        protected override Swatch Skin => timber.Frame;
        protected override Swatch Cope => timber.Frame;

        public override void Knob(Shape s, Vector3 point, float cap, float thick) =>
            s.Log(point + new Vector3(0f, -0.1f, 0f), point + new Vector3(0f, cap + 0.2f, 0f), thick * 0.62f, thick * 0.58f, timber.Frame, 8);

        protected override void Under(RoofPlane p) => RoofDeck.Wood(p, timber);

        protected override void Row(RoofPlane p, RoofRow row)
        {
            float apart = p.Even(Apart), first = p.First(apart);
            while (first - apart * 0.5f > 0.01f - p.Back)
                first -= apart;
            for (float x = first; x - apart * 0.5f < p.Reach - 0.01f; x += apart)
                Half(p, row, x, apart * 0.5f, row.Front - p.Shape.Vary(0f, 0.05f), High + p.Shape.Vary(-0.015f, 0.015f));
            foreach (float way in new[] { -1f, 1f })
            {
                if (way < 0f ? p.LeftSide : p.RightSide)
                    Side(p, row, way);
            }
        }

        // How high a row's flat undersides lie: over the round tops' feet of the row below.
        private static float Base(RoofRow row, float u) => Mathf.Lerp(Foot, Head, (u - row.Front) / (row.Top - row.Front));

        // One half log: the round, its sawn end down to the row below, and at the eave its flat side.
        private static void Half(RoofPlane p, RoofRow row, float x, float half, float front, float high)
        {
            Swatch bark = timber.Frame;
            float length = row.Top - front, drop = row.Eave ? 0f : 0.07f;
            Vector2 place = bark.Place(length, 0f, p.Shape.Random);
            List<RoofPoint> foot = new List<RoofPoint>(), head = new List<RoofPoint>();
            List<Vector3> end = new List<Vector3> { new Vector3(x + half, front, Base(row, front) - drop), new Vector3(x - half, front, Base(row, front) - drop) };
            for (int i = 0; i <= Parts; i++)
            {
                float turn = Mathf.PI * (1f - (float)i / Parts), side = Mathf.Cos(turn), over = Mathf.Sin(turn);
                Vector3 normal = new Vector3(side * high, 0.06f, over * half).normalized;
                foreach ((List<RoofPoint> ring, float u) in new[] { (foot, front), (head, row.Top) })
                    ring.Add(new RoofPoint(new Vector3(x + side * half, u, Base(row, u) + over * high), normal, bark.Round(u - front, (float)i / Parts * 0.5f, length, half, place)));
                end.Add(foot[i].At);
            }
            p.Strip(bark.Look, foot, head);
            p.Face(bark.End.Look, new Vector3(0f, -1f, 0f), c => bark.End.At((c.x - x) / (half * 2f) + 0.5f, (c.z - Base(row, front) + drop) / (High * 2f) + 0.35f, Vector2.one, Vector2.zero), end.ToArray());
            if (row.Eave)
                p.Face(timber.Board, new Vector3(0f, -0.2f, -1f), new Vector3(0f, 1f, 0f), end[0], end[1], new Vector3(x - half, p.Low, Bed), new Vector3(x + half, p.Low, Bed));
        }

        private static void Side(RoofPlane p, RoofRow row, float way)
        {
            float x = p.Side(way), from = row.Eave ? p.Low : row.Front;
            p.Face(timber.Frame, new Vector3(way, 0f, 0f), new Vector3(0f, 1f, 0f), new Vector3(x, row.Front, Base(row, row.Front)), new Vector3(x, row.Shown, Mathf.Max(Base(row, row.Shown), Bed)), new Vector3(x, row.Shown, Bed), new Vector3(x, from, Bed));
        }

        public override void Beam(RoofSpine spine) => Log(spine, spine.Height(0f, RoofDeck.Bottom) - 0.02f, 0.15f);

        public override void Cap(RoofSpine spine) => Log(spine, spine.Height(0f, 0.2f) - 0.02f, 0.17f);

        public override void Valley(RoofSpine spine) => Log(spine, spine.Height(0.1f, 0.16f), 0.2f);

        private static void Log(RoofSpine spine, float height, float radius) =>
            spine.Shape.Log(spine.Place(-spine.Past).Point(new Vector3(0f, 0f, height + 0.02f)), spine.Place(spine.Length + spine.Past).Point(new Vector3(0f, 0f, height)), radius * spine.Wide, radius * spine.Wide - 0.008f, timber.Frame, 8);
    }

    /// <summary>
    /// Yggdrasil wood: broad boards bent like the dvergr's staves, each rounded off at its foot, in rows that lie half a board
    /// apart. Half a board at a tile's side goes on in the next tile, so they are all alike.
    /// </summary>
    public sealed class CurvedBoards : RoofCover
    {
        private const float Wide = 2f / 3f, Bulge = 0.075f, Rounded = 0.2f, Thick = 0.06f;
        private const int Parts = 4;
        private static readonly Timber timber = Timber.Of(Tier.Yggdrasil);
        private static readonly Vector3 up = new Vector3(0f, 1f, 0f), across = new Vector3(1f, 0f, 0f);

        public override float Highest => Lift - 0.03f + Bulge;
        protected override (int Low, int Mid, int Steep) Rows => (4, 4, 6);
        protected override bool Open => true;
        protected override Swatch Skin => timber.Board;
        protected override Swatch Cope => timber.Frame;

        protected override void Under(RoofPlane p) => RoofDeck.Wood(p, timber);

        public override void Beam(RoofSpine spine) => RoofDeck.Spine(spine, timber.Frame, 0.22f, 0.13f);

        public override void Valley(RoofSpine spine) => spine.Carry(timber.Frame, spine.Trough(0.17f, Lift - 0.05f, 0.1f), 0f, spine.Length, 0.025f);

        // A bent board over the line, held by copper bands.
        public override void Cap(RoofSpine spine)
        {
            spine.Carry(timber.Board, Arch(spine, 0f), -spine.Past, spine.Length + spine.Past, 0.02f);
            foreach (float share in new[] { 0.17f, 0.83f })
                spine.Carry(timber.Iron, Arch(spine, 0.014f + spine.Hair * 4f), spine.Length * share - 0.05f, spine.Length * share + 0.05f);
        }

        private Vector2[] Arch(RoofSpine spine, float more)
        {
            const float wide = 0.2f;
            float low = spine.Height(wide, Lift) - RoofSpine.Skirt, high = spine.Height(0f, Lift) + 0.05f;
            List<Vector2> outline = new List<Vector2>();
            foreach (float turn in new[] { -90f, -55f, -20f, 20f, 55f, 90f })
                outline.Add(new Vector2(Mathf.Sin(turn * Mathf.Deg2Rad) * (wide + more), low + (high + more - low) * Mathf.Cos(turn * Mathf.Deg2Rad)));
            return spine.Closed(outline.ToArray());
        }

        protected override void Row(RoofPlane p, RoofRow row)
        {
            float wide = p.Even(Wide), first = row.Odd ? -p.Half : p.First(wide);
            while (first - wide * 0.5f > 0.01f - p.Back)
                first -= wide;
            for (float middle = first; middle - wide * 0.5f < p.Reach - 0.01f; middle += wide)
            {
                bool left = p.Back == p.Half && Mathf.Abs(middle + p.Half) < 0.01f, right = p.RightSide && Mathf.Abs(middle - p.Half) < 0.01f;
                Board(p, row, middle, wide, left ? 0f : -1f, right ? 0f : 1f);
            }
            if (p.LeftSide)
                Side(p, row, -1f);
            if (p.RightSide)
                Side(p, row, 1f);
        }

        // Its lower edge and its height at a share of its half width from the middle.
        private static float Foot(RoofRow row, float t) => row.Front + Rounded * t * t;

        private float Height(RoofRow row, float t, float u) => Lift - 0.03f + Bulge * (1f - t * t) - Thick / row.Step * (u - row.Front);

        private void Board(RoofPlane p, RoofRow row, float middle, float wide, float from, float to)
        {
            List<RoofPoint> foot = new List<RoofPoint>(), head = new List<RoofPoint>(), rim = new List<RoofPoint>(), under = new List<RoofPoint>(), back = new List<RoofPoint>();
            Swatch wood = timber.Board;
            Vector2 size = new Vector2(row.Top + Rounded - row.Front, wide), place = wood.Place(size.x, size.y, p.Shape.Random);
            if (from == 0f || to == 0f)
                place = new Vector2(0.1f, 0.2f);
            int parts = from == 0f || to == 0f ? Parts / 2 : Parts;
            for (int i = 0; i <= parts; i++)
            {
                float t = Mathf.Lerp(from, to, (float)i / parts), x = middle + t * wide * 0.5f, u = Foot(row, t), w = Height(row, t, u);
                Vector3 normal = new Vector3(4f * Bulge * t / wide, Thick / row.Step, 1f).normalized, outward = new Vector3(1.2f * Rounded * t / wide * 2f, -1f, 0f).normalized;
                Vector2 On(float at) => wood.At(at - row.Front, (t + 1f) * 0.5f * wide, size, place);
                foot.Add(new RoofPoint(new Vector3(x, u, w), normal, On(u)));
                head.Add(new RoofPoint(new Vector3(x, row.Top + Rounded, Height(row, t, row.Top + Rounded)), normal, On(row.Top + Rounded)));
                rim.Add(new RoofPoint(new Vector3(x, u, w), outward, On(u)));
                under.Add(new RoofPoint(new Vector3(x, u, w - (row.Eave ? Thick : Thick + Bulge + 0.01f)), outward, On(u + Thick)));
                back.Add(new RoofPoint(new Vector3(x, Mathf.Max(u, p.Low), Bed), new Vector3(0f, -0.3f, -1f), On(p.Low)));
            }
            p.Strip(wood.Look, foot, head);
            p.Strip(wood.Look, rim, under);
            if (row.Eave)
                p.Strip(wood.Look, under.ConvertAll(q => new RoofPoint(q.At, new Vector3(0f, -0.3f, -1f), q.Uv)), back);
        }

        private void Side(RoofPlane p, RoofRow row, float way)
        {
            float x = p.Side(way), t = row.Odd ? 0f : 1f, front = Foot(row, t), shown = row.Shown + (row.Odd ? Rounded : 0f);
            Vector3 On(float u, float less = 0f) => new Vector3(x, u, Height(row, t, u) - less);
            List<Vector3> face = new List<Vector3> { On(front), On(shown), new Vector3(x, shown, Bed) };
            if (row.Eave)
                face.AddRange(new[] { new Vector3(x, p.Low, Bed), On(front, Thick) });
            else
                face.Add(new Vector3(x, front, Bed));
            p.Face(timber.Board, across * way, up, face.ToArray());
        }
    }
}