using UnityEngine;

namespace EliteBuildingPieces.Sets.Town
{
    /// <summary>
    /// The rope between a lift's slings and its head: one straight length whose upper end is moved to the wheel, its strands
    /// kept at their own size, so it is drawn up and paid out instead of stretched. Its mesh is this lift's own.
    /// </summary>
    public sealed class LiftRope
    {
        private readonly Transform rope;
        private readonly Mesh mesh;
        private readonly Vector3[] points;
        private readonly Vector2[] strands;
        private readonly int ring;
        private readonly float perMetre;

        // The prefab's rope is a short one of two rings, the lower first.
        public LiftRope(Transform rope)
        {
            this.rope = rope;
            MeshFilter filter = rope.GetComponentInChildren<MeshFilter>(true);
            filter.sharedMesh = mesh = Object.Instantiate(filter.sharedMesh);
            (points, strands) = (mesh.vertices, mesh.uv);
            ring = points.Length / 2;
            perMetre = (strands[ring].x - strands[0].x) / Mathf.Max(0.01f, points[ring].y - points[0].y);
        }

        /// <summary>Drawn from its foot to this point of the world; to none, not at all.</summary>
        public void Show(Vector3? top)
        {
            if (rope.gameObject.activeSelf != top.HasValue)
                rope.gameObject.SetActive(top.HasValue);
            if (!top.HasValue)
                return;
            Vector3 way = top.Value - rope.position;
            rope.rotation = Quaternion.FromToRotation(Vector3.up, way);
            float length = way.magnitude;
            for (int i = 0; i < ring; i++)
            {
                points[ring + i].y = length;
                strands[ring + i].x = strands[i].x + perMetre * length;
            }
            mesh.vertices = points;
            mesh.uv = strands;
            mesh.RecalculateBounds();
        }

        public void Drop() => Object.Destroy(mesh);
    }
}
