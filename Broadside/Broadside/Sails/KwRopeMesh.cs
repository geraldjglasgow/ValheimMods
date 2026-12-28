using System;
using System.Collections.Generic;
using UnityEngine;

namespace Broadside
{
    /// <summary>
    /// A launched ship's mast's fixed ropes (shrouds, forestay, braces, the highest yard's halyard) drawn as one mesh of thin
    /// tubes (<see cref="KwRopeTubes"/>) in place of a line renderer each, a dozen a mast (2026-12-25), on the mast's "ropes".
    /// The lines stay, switched off, since a falling mast's ropes part one by one: as a fall begins, or a mast is shown fallen,
    /// the lines are switched on again and the mesh off (<see cref="Loose"/>), and once the mast is put back the mesh is again
    /// (<see cref="Bound"/>). The ropes that swing with a boom (its sheet and lift) stay lines of their own, and so do the
    /// ones that follow a sail up and down. Tied on again (a sea edit), the mast's fitting is made again and this with it. A
    /// mast on the dock keeps its lines, but one with climbable rigging (<see cref="KwShroudFan"/>), whose ratlines, a rope of
    /// hundreds of short turns, are drawn far better and cheaper as a mesh. Only drawn.
    /// </summary>
    public sealed class KwRopeMesh : MonoBehaviour
    {
        private const string MeshName = "fixed_ropes", Lift = "lift", BoomSheet = "sheet_boom";
        private const int Least = 2;
        private readonly List<LineRenderer> lines = new List<LineRenderer>();
        private MeshRenderer? look;

        /// <summary>The fixed ropes just laid under a mast's "ropes" drawn as one mesh, on a launched ship or with climbable rigging.</summary>
        public static void Make(Transform ropes, Material? rope)
        {
            if (!KwShipBody.Drawn || rope == null)
                return;
            KwHoleMesh mesh = new KwHoleMesh();
            List<LineRenderer> found = new List<LineRenderer>();
            bool climbed = false;
            foreach (Transform child in ropes)
            {
                if (child.TryGetComponent(out LineRenderer line) && Fixed(child.name) && line.positionCount > 1)
                    found.Add(line);
                climbed |= Ratlines(child.name);
            }
            if (found.Count < Least || (!climbed && ropes.GetComponentInParent<KwShipBody>() == null))
                return;
            found.ForEach(line => Add(mesh, line));
            KwRopeMesh made = ropes.gameObject.AddComponent<KwRopeMesh>();
            made.lines.AddRange(found);
            made.look = Drawn(ropes, mesh, rope);
            made.Show(true);
        }

        private static bool Ratlines(string name) => name.StartsWith(KwShroudFan.Rungs, StringComparison.Ordinal);

        private static bool Fixed(string name) => name != Lift && !name.StartsWith(BoomSheet, StringComparison.Ordinal);

        // A line's points as it stands under the ropes (its own space is theirs: made at their origin).
        private static void Add(KwHoleMesh mesh, LineRenderer line)
        {
            Vector3[] points = new Vector3[line.positionCount];
            line.GetPositions(points);
            KwRopeTubes.Add(mesh, points, line.widthMultiplier, Ratlines(line.name) ? KwRopeTubes.Few : KwRopeTubes.Sides);
        }

        private static MeshRenderer Drawn(Transform ropes, KwHoleMesh data, Material rope)
        {
            Mesh mesh = new Mesh { name = "KW_fixed_ropes" };
            KwHoleMeshes.Write(data, mesh);
            GameObject made = new GameObject(MeshName) { layer = ropes.gameObject.layer };
            made.transform.SetParent(ropes, false);
            made.AddComponent<MeshFilter>().sharedMesh = mesh;
            made.AddComponent<KwMeshOwner>();
            MeshRenderer renderer = made.AddComponent<MeshRenderer>();
            (renderer.sharedMaterial, renderer.shadowCastingMode) = (rope, UnityEngine.Rendering.ShadowCastingMode.Off);
            return renderer;
        }

        /// <summary>A mast's fixed ropes each drawn on its own from now on (it falls, or has fallen); nothing for a fitting without them.</summary>
        public static void Loose(Transform? fitting) => Of(fitting)?.Show(false);

        /// <summary>A mast's fixed ropes drawn as one mesh again (it stands).</summary>
        public static void Bound(Transform? fitting) => Of(fitting)?.Show(true);

        private static KwRopeMesh? Of(Transform? fitting)
        {
            KwRopeMesh? ropes = fitting != null ? fitting.GetComponentInChildren<KwRopeMesh>(true) : null;
            return ropes != null ? ropes : null;
        }

        private void Show(bool one)
        {
            if (look != null)
                look.enabled = one;
            foreach (LineRenderer line in lines)
            {
                if (line != null)
                    line.enabled = !one;
            }
        }
    }
}
