using System.Collections.Generic;
using UnityEngine;

namespace Broadside
{
    /// <summary>
    /// A ship decoration drawn as plain data, in kit axes from its origin (x out from what it stands on or hangs from, or
    /// forward; y left; z up): for each node (the body, or a part that moves about a pivot of its own: a swinging lantern, a
    /// compass's card, a bell) a mesh a look, the points its components work from, and its boxes, solid or only aimed at.
    /// <see cref="KwDecoModel"/> makes the prefab from it; the offline check and the contact sheet read the same.
    /// </summary>
    public sealed class KwDecoDraft
    {
        public const string Body = "";

        private readonly List<Node> nodes = new List<Node>();
        private Node now;

        public KwDecoDraft() => now = Add(Body, Vector3.zero);

        public sealed class Node
        {
            public Node(string name, Vector3 pivot) => (Name, Pivot) = (name, pivot);

            public string Name { get; }
            public Vector3 Pivot { get; }
            public Dictionary<KwDecoLook, MeshBuilder> Meshes { get; } = new Dictionary<KwDecoLook, MeshBuilder>();
            internal Dictionary<KwDecoLook, KwDecoPen> Pens { get; } = new Dictionary<KwDecoLook, KwDecoPen>();
        }

        public IReadOnlyList<Node> Nodes => nodes;

        /// <summary>Points by name, each under the node it was put down in.</summary>
        public List<(string Name, Vector3 At, string Node)> Points { get; } = new List<(string Name, Vector3 At, string Node)>();

        /// <summary>Boxes: solid ones the crew bumps into and stands on; the others only aimed at (hover, hammer).</summary>
        public List<(string Name, Vector3 Min, Vector3 Max, bool Solid)> Boxes { get; } = new List<(string Name, Vector3 Min, Vector3 Max, bool Solid)>();

        /// <summary>The pen for a look in the node being drawn.</summary>
        public KwDecoPen this[KwDecoLook look]
        {
            get
            {
                if (now.Pens.TryGetValue(look, out KwDecoPen pen))
                    return pen;
                MeshBuilder mesh = now.Meshes[look] = new MeshBuilder(now.Pivot);
                return now.Pens[look] = new KwDecoPen(mesh, look);
            }
        }

        /// <summary>What is drawn from here on belongs to a part turning about a pivot (<see cref="Body"/>: the body again).</summary>
        public void In(string node, Vector3 pivot = default) => now = nodes.Find(n => n.Name == node) ?? Add(node, pivot);

        private Node Add(string name, Vector3 pivot)
        {
            Node made = new Node(name, pivot);
            nodes.Add(made);
            return made;
        }

        public void Point(string name, Vector3 at) => Points.Add((name, at, now.Name));

        public void Solid(Vector3 min, Vector3 max, string name = "col_body") => Boxes.Add((name, min, max, true));

        public void Soft(Vector3 min, Vector3 max, string name = "hit_body") => Boxes.Add((name, min, max, false));
    }
}
