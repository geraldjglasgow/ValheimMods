using System.Collections.Generic;
using System.Linq;
using EliteBuildingPieces.Kit;
using UnityEngine;

namespace EliteBuildingPieces.Sets.CarvedWood.Carving
{
    /// <summary>A corner of a carved face in the pattern's own space (x, y, out of the wood), the way it faces, its texture place.</summary>
    public readonly struct Corner
    {
        public Corner(Vector3 at, Vector3 way, Vector2 map)
        {
            (At, Way, Map) = (at, way, map);
        }

        public Vector3 At { get; }
        public Vector3 Way { get; }
        public Vector2 Map { get; }

        public static Corner Lerp(Corner a, Corner b, float t) =>
            new Corner(Vector3.Lerp(a.At, b.At, t), Vector3.Lerp(a.Way, b.Way, t), Vector2.Lerp(a.Map, b.Map, t));
    }

    /// <summary>
    /// Lays the flat faces of carved work on their wood: each is folded where the wood turns a corner, cut off and closed
    /// where the wood ends, and shares its corners with the faces laid just before it.
    /// </summary>
    public sealed class Skin
    {
        private const float Tiny = 1e-5f;

        // How many corners back one may be shared.
        private const int Reach = 24;

        private readonly MeshPart part;
        private readonly Ground ground;
        private readonly IReadOnlyList<Edge> edges;
        private readonly float sunk;
        private readonly List<(Vector3 At, Vector3 Way, Vector2 Map, int Flat, int Index)> late = new List<(Vector3, Vector3, Vector2, int, int)>();

        /// <summary>For carving within the edges given (<see cref="Ground.Edges"/>), whose foot is so deep in the wood.</summary>
        public Skin(MeshPart part, Ground ground, IReadOnlyList<Edge> edges, float sunk)
        {
            (this.part, this.ground, this.edges, this.sunk) = (part, ground, edges, sunk);
        }

        /// <summary>A flat face, its corners in order round it.</summary>
        public void Lay(params Corner[] face)
        {
            List<Corner> rest = face.ToList();
            foreach (Edge edge in edges.Where(e => e.End))
            {
                List<Corner> kept = Side(rest, edge, 1f, out List<Corner> cut);
                if (cut.Count == 2)
                    Close(cut[0], cut[1], edge);
                rest = kept;
                if (rest.Count < 3)
                    return;
            }
            Fold(rest);
        }

        // Folded over the wood's corners, which come in order along x.
        private void Fold(List<Corner> face)
        {
            foreach (Edge edge in edges.Where(e => !e.End))
            {
                List<Corner> before = Side(face, edge, 1f, out _), beyond = Side(face, edge, -1f, out _);
                if (before.Count >= 3)
                    Put(before);
                if (beyond.Count < 3)
                    return;
                face = beyond;
            }
            Put(face);
        }

        // The part of a face before a line (or beyond it), and where the line cuts it.
        private static List<Corner> Side(List<Corner> face, Edge edge, float side, out List<Corner> cut)
        {
            List<Corner> kept = new List<Corner>();
            cut = new List<Corner>();
            if (face.TrueForAll(c => edge.Beyond(c.At) * side > -Tiny))
                return kept;
            for (int i = 0; i < face.Count; i++)
            {
                Corner a = face[i], b = face[(i + 1) % face.Count];
                float from = edge.Beyond(a.At) * side, to = edge.Beyond(b.At) * side;
                if (from <= Tiny)
                    kept.Add(a);
                if ((from > Tiny && to < -Tiny) || (from < -Tiny && to > Tiny))
                {
                    Corner at = Corner.Lerp(a, b, from / (from - to));
                    kept.Add(at);
                    cut.Add(at);
                }
            }
            return kept;
        }

        // Where the wood ends the relief is sawn off with it: a face from the cut down to its foot.
        private void Close(Corner a, Corner b, Edge edge)
        {
            if (a.At.z <= Tiny - sunk && b.At.z <= Tiny - sunk)
                return;
            Vector3 way = new Vector3(edge.Across.x, edge.Across.y, 0f);
            List<Corner> face = new List<Corner> { new Corner(a.At, way, a.Map), new Corner(b.At, way, b.Map) };
            foreach (Corner c in new[] { b, a })
            {
                if (c.At.z > Tiny - sunk)
                    face.Add(new Corner(new Vector3(c.At.x, c.At.y, -sunk), way, c.Map));
            }
            Fold(face);
        }

        // A face that lies on one side of the wood.
        private void Put(List<Corner> face)
        {
            Vector2 middle = Vector2.zero;
            face.ForEach(c => middle += (Vector2)c.At / face.Count);
            int flat = ground.Flat(middle);
            int[] corners = face.Select(c => Share(c, flat)).ToArray();
            for (int i = 1; i + 1 < corners.Length; i++)
                part.Triangle(corners[0], corners[i], corners[i + 1]);
        }

        private int Share(Corner c, int flat)
        {
            foreach ((Vector3 at, Vector3 way, Vector2 map, int side, int index) in late)
            {
                if (side == flat && (at - c.At).sqrMagnitude < 1e-9f && (way - c.Way).sqrMagnitude < 1e-3f && (map - c.Map).sqrMagnitude < 1e-7f)
                    return index;
            }
            int made = part.Vertex(ground.Point(c.At, flat), ground.Way(c.At, c.Way, flat), c.Map);
            if (late.Count == Reach)
                late.RemoveAt(0);
            late.Add((c.At, c.Way, c.Map, flat, made));
            return made;
        }
    }
}
