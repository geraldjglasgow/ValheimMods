using System;
using System.Collections.Generic;
using UnityEngine;

namespace Broadside
{
    /// <summary>
    /// The dry dock near the area as one box turned the way it really lies (<see cref="KwDecorKeepClear"/>): along its keel
    /// block guide (else the first keel block or part of the ship read), round every one of its pieces and the ship designed
    /// on it, each grown by its margin, so a scene beside it stands square to it.
    /// </summary>
    public sealed class KwDecorDock
    {
        private const string Guide = "KW_dockguide";
        private readonly List<(Vector3 At, float Margin)> corners = new List<(Vector3, float)>();
        private Transform? along;
        private bool guided;

        public void Add(Piece piece, float margin)
        {
            bool guide = piece.name.StartsWith(Guide, StringComparison.Ordinal);
            if (along == null || (guide && !guided))
                (along, guided) = (piece.transform, guide);
            foreach (Collider collider in piece.GetComponentsInChildren<Collider>())
                Corners(collider, margin);
            corners.Add((piece.transform.position, margin));
        }

        // A collider's corners as it is turned: a box's and a mesh's own, any other's world box.
        private void Corners(Collider collider, float margin)
        {
            (Bounds box, Transform? of) = collider switch
            {
                BoxCollider b => (new Bounds(b.center, b.size), b.transform),
                MeshCollider m when m.sharedMesh != null => (m.sharedMesh.bounds, m.transform),
                _ => (collider.bounds, (Transform?)null),
            };
            for (int c = 0; c < 8; c++)
            {
                Vector3 at = box.center + Vector3.Scale(box.extents, new Vector3((c & 1) == 0 ? -1f : 1f, (c & 2) == 0 ? -1f : 1f, (c & 4) == 0 ? -1f : 1f));
                corners.Add((of != null ? of.TransformPoint(at) : at, margin));
            }
        }

        /// <summary>The box; null with no piece of a dry dock.</summary>
        public KwDecorBox? Box()
        {
            if (along == null)
                return null;
            Vector3 right = new Vector3(along.right.x, 0f, along.right.z).normalized, forward = new Vector3(-right.z, 0f, right.x), origin = along.position;
            (float x0, float x1, float z0, float z1) = (float.MaxValue, float.MinValue, float.MaxValue, float.MinValue);
            foreach ((Vector3 at, float margin) in corners)
            {
                float x = Vector3.Dot(at - origin, right), z = Vector3.Dot(at - origin, forward);
                (x0, x1, z0, z1) = (Mathf.Min(x0, x - margin), Mathf.Max(x1, x + margin), Mathf.Min(z0, z - margin), Mathf.Max(z1, z + margin));
            }
            Vector3 middle = origin + right * ((x0 + x1) / 2f) + forward * ((z0 + z1) / 2f);
            return new KwDecorBox(middle, right, (x1 - x0) / 2f, (z1 - z0) / 2f);
        }
    }
}
