using System;
using System.Collections.Generic;
using UnityEngine;

namespace Broadside
{
    /// <summary>
    /// A mast's ropes and the fittings they are made fast to, as meshes where nothing moves: in a saved ship's hammer ghost
    /// (<see cref="KwSailGhost"/>, tied on to the blueprint's own pieces) and in the sail tool's see-through preview
    /// (<see cref="KwSailPreview"/>, tied on to the dock's pieces round the place the mast would stand), its sails fully set
    /// (<see cref="KwRigRopes.All"/>), each rope a thin tube in the game's rope; and what the sail window says of climbable
    /// rigging where its mast would stand (<see cref="Note"/>). Clients only, as the ghosts and previews are.
    /// </summary>
    public static class KwRigGhost
    {
        /// <summary>A blueprint mast's ropes and fittings under a hammer entry, placed from its anchor as its look is.</summary>
        public static void Mast(GameObject entry, Matrix4x4 at, KwBlueprint blueprint, KwBpPiece piece, List<Mesh> meshes)
        {
            try
            {
                if (!KwMastSpec.TryParse(KwShipParts.Saved(piece), out KwMastSpec mast))
                    return;
                List<KwSailLayout> sails = KwSailLayout.Of(mast);
                foreach ((Mesh mesh, Material? look) in Meshes(new KwRigPlan(new KwRigShip(blueprint.Pieces, piece), sails), sails))
                    Part(entry, KwSailGhost.Baked(mesh, at), look, meshes);
            }
            catch (Exception e)
            {
                Log.Warn($"Broadside: a mast's ropes were left out of the saved ship {blueprint.Name}'s ghost: {e.Message}");
            }
        }

        /// <summary>The sail tool's preview's cloths with the mast's ropes and fittings added, tied on to the dock round the place.</summary>
        public static List<(Mesh Mesh, Material? Look, Matrix4x4 At)> Preview(List<(Mesh Mesh, Material? Look, Matrix4x4 At)> cloths, KwMastSpec mast, Vector3 at, Quaternion turn)
        {
            try
            {
                List<KwSailLayout> sails = KwSailLayout.Of(mast);
                KwRigPlan plan = new KwRigPlan(KwShipBody.Drawn ? KwRigSource.Dock(at, turn) : null, sails);
                foreach ((Mesh mesh, Material? look) in Meshes(plan, sails))
                    cloths.Add((mesh, look, Matrix4x4.identity));
            }
            catch (Exception e)
            {
                Log.Warn($"Broadside: the mast's ropes were left out of its preview: {e.Message}");
            }
            return cloths;
        }

        /// <summary>What the sail window says when the ship round the mast last shown takes climbable rigging on one side only, or on none.</summary>
        public static string Note(KwMastSpec mast) => !mast.Tops.Climb || sides > 1 ? ""
            : sides == 1 ? "Only one side here has room for climbable rigging; the other keeps its plain shroud."
            : "No room for climbable rigging here: the mast keeps its plain shrouds.";

        // How many sides of the mast last drawn took climbable rigging.
        private static int sides = 2;

        /// <summary>Every rope as tubes in the game's rope, and the fittings' meshes (the mast's kit placed in Unity axes).</summary>
        public static List<(Mesh Mesh, Material? Look)> Meshes(KwRigPlan plan, List<KwSailLayout> sails)
        {
            MeshBuilder tubes = new MeshBuilder(Vector3.zero);
            KwHoleMesh ratlines = new KwHoleMesh();
            foreach (KwRigRope rope in KwRigRopes.All(plan, sails))
            {
                if (rope.Name.StartsWith(KwShroudFan.Rungs, StringComparison.Ordinal))
                    KwRopeTubes.Add(ratlines, rope.Points.ConvertAll(KwMesh.ToUnity), rope.Width, KwRopeTubes.Few);
                else
                    KwTieShapes.Tube(tubes, rope.Points, rope.Width);
            }
            sides = plan.Webs.Count;
            List<(Mesh Mesh, Material? Look)> meshes = KwTieLook.Meshes(plan.Ties);
            meshes.Add((tubes.ToMesh("kw_ropes"), KwSailCloth.Rope));
            if (ratlines.Count > 0)
                meshes.Add((Made(ratlines), KwSailCloth.Rope));
            return meshes;
        }

        private static Mesh Made(KwHoleMesh data)
        {
            Mesh mesh = new Mesh { name = "kw_ratlines" };
            KwHoleMeshes.Write(data, mesh);
            return mesh;
        }

        // One mesh under the entry, kept with the entry's meshes.
        private static void Part(GameObject entry, Mesh mesh, Material? look, List<Mesh> meshes)
        {
            meshes.Add(mesh);
            GameObject part = new GameObject("rigging") { layer = entry.layer };
            part.transform.SetParent(entry.transform, false);
            part.AddComponent<MeshFilter>().sharedMesh = mesh;
            part.AddComponent<MeshRenderer>().sharedMaterial = look;
        }
    }
}
