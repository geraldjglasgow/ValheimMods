using System.Linq;
using EliteCreaturesPack.Outlaws.Data;
using UnityEngine;

namespace EliteCreaturesPack.Outlaws.Look
{
    /// <summary>The Archer's bow bends as it is drawn, and the arrow in his hand is gone while the one he loosed flies.</summary>
    internal sealed class OutlawBow
    {
        private const float Least = 0.004f;
        private readonly OutlawPart part;
        private readonly Mesh mesh;
        private readonly Vector3[] points;
        private readonly GameObject arrow;
        private float drawn = -1f;

        private OutlawBow(OutlawPart part, MeshFilter bow, GameObject arrow)
        {
            (this.part, this.arrow) = (part, arrow);
            points = new Vector3[part.Points.Length];
            // his own copy: the prefab's mesh is shared by every archer
            bow.sharedMesh = mesh = Object.Instantiate(bow.sharedMesh);
            mesh.MarkDynamic();
        }

        public static OutlawBow? Of(OutlawFile file, Transform rig)
        {
            OutlawPart? part = file.Held.FirstOrDefault(h => h.Drawn != null);
            if (part == null)
            {
                return null;
            }
            MeshFilter[] held = rig.GetComponentsInChildren<MeshFilter>(true);
            return new OutlawBow(part, held.First(m => m.name == "bow"), held.First(m => m.name == "arrow").gameObject);
        }

        public void Rest() => Draw(0f, false);

        public void Draw(float share, bool loosed)
        {
            if (arrow.activeSelf == loosed)
            {
                arrow.SetActive(!loosed);
            }
            if (Mathf.Abs(share - drawn) < Least)
            {
                return;
            }
            drawn = share;
            for (int i = 0; i < points.Length; i++)
            {
                points[i] = Vector3.LerpUnclamped(part.Points[i], part.Drawn![i], share);
            }
            mesh.vertices = points;
        }

        public void Drop() => Object.Destroy(mesh);
    }
}
