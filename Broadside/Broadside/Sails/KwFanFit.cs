using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Broadside
{
    /// <summary>
    /// Where one side of a climbable mast's shrouds comes down (<see cref="KwShroudFan"/>). On a mast with only square sails
    /// the fan stands from about abreast of the mast to a little abaft it, clear behind the sails; on one with a sail along
    /// the ship it stands before the mast, so its boom swings out to it as far as a real one's goes
    /// (<see cref="KwFanBoom"/>). The feet are on the hull's side, all on one run of it (on a mast standing on a cabin's
    /// roof, that roof's edge first; on a cabin's edge where a cabin stands at the hull's side abreast). A place is taken
    /// when every shroud is clear of the ship's solids (<see cref="KwRigClear"/>: decks, cabins, railings, sails, yards and
    /// other masts), no other mast's boom sweeps it, no chainplate crosses a gunport or window, and a climber passes up
    /// outside it; and only on the mast's own part of the side, about halfway to the next mast (<see cref="KwFanGround.Reach"/>),
    /// so two masts' shrouds never meet; else it is moved along the side a little at a time, then made with a shroud less. Plain maths over the
    /// ship's saved shapes, so every screen finds the same.
    /// </summary>
    internal sealed class KwFanFit
    {
        // The boom's swing that is as good as any, and the least that will do; the shrouds' slant out over their height.
        private const float Free = 60f, Least = 38f, Steepest = 0.09f, Flattest = 1.1f;

        // How far the first foot may be off its place along the side, and the next off theirs (round a gunport), the least room
        // between two; how far over the next another may stand; a climber's girth; the steps the fan is moved in.
        private const float Near = 0.06f, Give = 0.22f, Apart = 0.36f, Step = 0.35f, Girth = 0.2f, Move = 0.1f, Rough = 0.4f;
        private const int Moves = 20;

        private readonly KwRigShip ship;
        private readonly List<Vector3> taken;
        private readonly List<KwSailLayout> booms;
        private readonly KwSailLayout m;
        private readonly float side, head, yard;
        private readonly Dictionary<KwRigEdge, bool> feet = new Dictionary<KwRigEdge, bool>();
        private readonly Dictionary<(KwRigEdge, KwRigEdge, int), KwFan?> tried = new Dictionary<(KwRigEdge, KwRigEdge, int), KwFan?>();

        public KwFanFit(KwRigShip ship, List<Vector3> taken, List<KwSailLayout> sails, float side, float head)
        {
            (this.ship, this.taken, this.side, this.head, m) = (ship, taken, side, head, sails[0]);
            booms = sails.FindAll(s => !s.Square);
            List<KwSailLayout> yards = m.Tops.Any ? new List<KwSailLayout>() : sails.FindAll(s => s.Square && s.At > head - 0.5f);
            yard = yards.Count > 0 ? yards.ConvertAll(s => s.At - s.Spar).Min() : float.MaxValue;
        }

        /// <summary>The best fan the side takes; null when it takes none.</summary>
        public KwFan? Find()
        {
            foreach (List<KwRigEdge> edges in Grounds())
            {
                for (int n = head < 8.5f ? 2 : head < 13.5f ? 3 : 4; n >= 2; n--)
                {
                    KwFan? fan = Along(edges, n);
                    if (fan != null)
                        return fan;
                }
            }
            return null;
        }

        // The runs of the ship's side a fan may stand on, best first: the roof the mast stands on, the hull's side, a cabin's edge.
        private IEnumerable<List<KwRigEdge>> Grounds()
        {
            List<KwRigCabin?> grounds = new List<KwRigCabin?> { null };
            (float aft, float fore) = KwFanGround.Reach(ship, booms.Count > 0);
            if (ship.Base != null)
                grounds.Insert(0, ship.Base);
            grounds.AddRange(ship.Cabins.FindAll(c => c != ship.Base));
            foreach (KwRigCabin? ground in grounds)
            {
                List<KwRigEdge> edges = ship.Edges.FindAll(e => e.Roof == ground && e.At.y * side > 0.3f && e.At.x > aft && e.At.x < fore && !KwFanGround.Opened(ship, e));
                if (edges.Count > 0)
                    yield return edges;
            }
        }

        // A fan of so many shrouds moved along the side until it fits: the first that leaves the boom free enough, else the
        // one that leaves it most.
        private KwFan? Along(List<KwRigEdge> edges, int n)
        {
            KwFan? best = null;
            for (int k = 0; k <= 2 * Moves; k++)
            {
                float shift = Move * (booms.Count > 0 ? k : k % 2 == 1 ? -(k + 1) / 2 : k / 2);
                KwFan? fan = Try(edges, n, shift);
                if (fan == null)
                    continue;
                if (fan.Web.Boom >= Free)
                    return fan;
                best = best == null || fan.Web.Boom > best.Web.Boom ? fan : best;
            }
            return best;
        }

        // The room between two shrouds' feet: half a metre, a little more under a tall mast.
        private float Gap => Mathf.Clamp(0.3f + 0.025f * head, 0.5f, 0.6f);

        // Where the foremost shroud aims: the plain shroud's place abaft the mast one of the fan's, the foremost no further
        // forward than abreast of the mast; with a boom behind the mast, the whole fan from a little before it on.
        private float Foremost(int n, float shift)
        {
            if (booms.Count > 0)
                return 0.3f + shift + (n - 1) * Gap;
            float abaft = KwRigRopes.Abaft(m);
            return Mathf.Min(shift - abaft + Gap * Mathf.Min(n - 1, Mathf.Floor((abaft + 0.05f) / Gap)), 0.1f);
        }

        private KwFan? Try(List<KwRigEdge> edges, int n, float shift)
        {
            List<KwRigEdge> chosen = new List<KwRigEdge>();
            for (int i = 0; i < n; i++)
            {
                KwRigEdge? foot = Foot(edges, i == 0 ? Foremost(n, shift) : chosen[i - 1].At.x - Gap, i == 0 ? Near : Give);
                if (foot == null || (i > 0 && (chosen[i - 1].At.x - foot.At.x < Apart || Mathf.Abs(foot.At.z - chosen[i - 1].At.z) > Step)))
                    return null;
                chosen.Add(foot);
            }
            (KwRigEdge, KwRigEdge, int) key = (chosen[0], chosen[n - 1], n);
            if (!tried.TryGetValue(key, out KwFan? fan))
                tried[key] = fan = Rigged(chosen);
            return fan;
        }

        // The fan on its feet, its shrouds from their own places round the mast; null when something is in its way.
        private KwFan? Rigged(List<KwRigEdge> chosen)
        {
            List<KwRigTie> ties = new List<KwRigTie>();
            List<List<Vector3>> shrouds = new List<List<Vector3>>();
            for (int i = 0; i < chosen.Count; i++)
            {
                KwRigAsk ask = new KwRigAsk(ship, Head(i, chosen.Count), KwTieKind.Deadeye, taken);
                ties.Add(ask.At(chosen[i]));
                if (!ask.Clear(ties[i]))
                    return null;
                shrouds.Add(KwSailRigging.Sag(ask.From, ties[i].End));
            }
            KwRatWeb web = new KwRatWeb(side, shrouds) { Ceiling = yard };
            if (!web.Tall || KwFanBoom.Swept(web, ship.Booms))
                return null;
            foreach (KwSailLayout s in booms)
                web.Boom = Mathf.Min(web.Boom, KwFanBoom.Most(web, s));
            return web.Boom >= Least && KwFanGround.Lane(ship, web, Girth) ? new KwFan(web, shrouds, ties) : null;
        }

        // A shroud's head: round the mast's side, the foremost shroud's foremost.
        private Vector3 Head(int i, int n)
        {
            float r = KwMastTops.RadiusAt(m.Mast, head) + 0.015f, turn = Mathf.Lerp(0.75f, -0.75f, i / (n - 1f));
            return new Vector3(r * Mathf.Sin(turn), side * r * Mathf.Cos(turn), head);
        }

        // The place nearest one along the side, within a reach of it, that takes a shroud.
        private KwRigEdge? Foot(List<KwRigEdge> edges, float x, float reach)
        {
            KwRigEdge? edge = null;
            foreach (KwRigEdge e in edges)
            {
                float off = Mathf.Abs(e.At.x - x);
                if (off <= reach && (edge == null || off < Mathf.Abs(edge.At.x - x)) && Takes(e))
                    edge = e;
            }
            return edge;
        }

        // Whether a place takes a shroud from the mast's side: free, at a sensible slant and, at a rough look, clear (worked out
        // once a place; the fan's own shrouds are looked at closely when it is rigged).
        private bool Takes(KwRigEdge edge)
        {
            if (feet.TryGetValue(edge, out bool takes))
                return takes;
            Vector3 top = new Vector3(0f, side * KwMastTops.RadiusAt(m.Mast, head), head);
            KwRigAsk ask = new KwRigAsk(ship, top, KwTieKind.Deadeye, taken);
            KwRigTie tie = ask.At(edge);
            float slant = Mathf.Abs(tie.End.y - top.y) / Mathf.Max(top.z - tie.End.z, 0.1f);
            return feet[edge] = slant > Steepest && slant < Flattest && ask.Free(tie) && KwRigClear.Clear(ship, top, tie.End, Rough);
        }
    }

    /// <summary>What else a fan of shrouds must keep clear of (<see cref="KwFanFit"/>): the openings in the side under it, and room for the climber.</summary>
    internal static class KwFanGround
    {
        // How far to each side of an opening a chainplate keeps, and how far its foot reaches over the drop to it.
        private const float Beside = 0.1f, Over = 0.08f;

        // How far along the side a fan reaches at most, how far short of its share of the way to the next mast; the share of a
        // mast with a boom against one without, whose shrouds have the more need of the room between them.
        private const float Most = 4f, Short = 0.2f, Boomed = 0.6f;

        /// <summary>
        /// How far aft and forward of the mast its shrouds may come down: short of its share of the way to the next mast each
        /// way, half of it, or more for a mast with a boom next to one without. Each mast works out the same share for both.
        /// </summary>
        public static (float Aft, float Fore) Reach(KwRigShip ship, bool boom)
        {
            (float aft, float fore) = (-Most, Most);
            foreach ((Vector3 foot, bool other) in ship.Masts)
            {
                float share = boom == other ? 0.5f : boom ? Boomed : 1f - Boomed;
                if (foot.x < 0f)
                    aft = Mathf.Max(aft, foot.x * share + Short);
                else
                    fore = Mathf.Min(fore, foot.x * share - Short);
            }
            return (aft, fore);
        }

        /// <summary>Whether a chainplate at an edge would lie across an opening cut in the hull's side under it (a gunport, a window, a doorway).</summary>
        public static bool Opened(KwRigShip ship, KwRigEdge edge)
        {
            foreach (KwAnchorHull hull in ship.Hull.Hulls)
            {
                Vector3 foot = hull.Pose.Local(edge.Below);
                foreach (KwOpening o in hull.Openings)
                {
                    if (o.OnPort == foot.y > 0f && foot.x > o.U0 - Beside && foot.x < o.U1 + Beside && foot.z < o.Top + Over && foot.z + KwRigEdges.Drop > o.Sill)
                        return true;
                }
            }
            return false;
        }

        /// <summary>Whether a climber of a girth passes up the web's outboard side without meeting any of the ship's solids.</summary>
        public static bool Lane(KwRigShip ship, KwRatWeb web, float girth)
        {
            List<KwAnchorSolid> near = ship.Near(web.Root(web.Low), web.Root(web.High) + web.Up * 1.8f, girth);
            for (float z = web.Low; z < web.High; z += 0.3f)
            {
                foreach (float up in new[] { 0.3f, 0.9f, 1.5f })
                {
                    Vector3 p = web.Root(z) + web.Up * up;
                    if (near.Exists(solid => solid.Blocks(p, girth, true)))
                        return false;
                }
            }
            return true;
        }
    }
}
