using System.Collections.Generic;
using UnityEngine;

namespace Broadside
{
    /// <summary>
    /// The thinned meshes of <see cref="KwFarLook"/>, one for each mesh asked for and shared by every piece that wears it:
    /// the mesh read on the main thread, thinned off it (<see cref="KwFarMesh"/>, <see cref="KwOffMain"/>), written back on
    /// it, one a frame at most; then the pieces that waited lay their levels again. A mesh Unity cannot read, or that comes
    /// out with more than <see cref="Worth"/> of its triangles, has none. Ticks only while there is work.
    /// </summary>
    public sealed class KwFarWork : MonoBehaviour
    {
        private const float Worth = 0.85f;
        private static readonly Dictionary<Mesh, Mesh?> made = new Dictionary<Mesh, Mesh?>();
        private static readonly Queue<(Mesh Mesh, float Cell)> waiting = new Queue<(Mesh Mesh, float Cell)>();
        private static readonly Dictionary<Mesh, List<KwFarLook>> askers = new Dictionary<Mesh, List<KwFarLook>>();
        private static KwFarWork? worker;
        private Mesh? on;
        private int triangles;
        private KwOffMainJob<KwHoleMesh>? job;
        private bool broken;

        /// <summary>
        /// A mesh thinned to a cell size, or null when it has none; null too while it is being made, the look then laid again
        /// (<see cref="KwFarLook.Lay"/>) and lagging set.
        /// </summary>
        public static Mesh? Of(Mesh mesh, float cell, KwFarLook asker, ref bool lagging)
        {
            if (made.TryGetValue(mesh, out Mesh? thin))
                return thin;
            if (!mesh.isReadable)
                return made[mesh] = null;
            lagging = true;
            if (askers.TryGetValue(mesh, out List<KwFarLook> already))
            {
                already.Add(asker);
                return null;
            }
            askers[mesh] = new List<KwFarLook> { asker };
            waiting.Enqueue((mesh, cell));
            Work();
            return null;
        }

        /// <summary>A look gone before its meshes came.</summary>
        public static void Forget(KwFarLook asker)
        {
            foreach (List<KwFarLook> looks in askers.Values)
                looks.Remove(asker);
        }

        private static void Work()
        {
            if (worker == null)
            {
                worker = new GameObject("Broadside_FarWork").AddComponent<KwFarWork>();
                DontDestroyOnLoad(worker.gameObject);
            }
            worker.enabled = true;
        }

        // A throw is reported once and leaves every look as it is from then on.
        private void Update()
        {
            if (broken)
                return;
            broken = true;
            KwShipBody.Step("Broadside far meshes", () =>
            {
                Next();
                broken = false;
            });
            enabled = !broken && (on != null || waiting.Count > 0);
        }

        private void Next()
        {
            if (job != null && !job.Done)
                return;
            if (job != null)
                Take();
            if (waiting.Count == 0 || !KwOffMain.Free)
                return;
            (Mesh mesh, float cell) = waiting.Dequeue();
            if (mesh == null)
                return;
            KwHoleMesh whole = KwHoleMeshes.Read(mesh);
            (on, triangles) = (mesh, KwFarMesh.Triangles(whole));
            job = KwOffMain.Start(() => KwFarMesh.Of(whole, cell));
        }

        // The finished mesh written and kept, and the looks that waited for it laid again.
        private void Take()
        {
            (KwOffMainJob<KwHoleMesh> done, Mesh mesh) = (job!, on!);
            (job, on) = (null, null);
            if (done.Error != null)
                Log.Warn($"Broadside: the mesh {mesh.name} could not be thinned for far off: {done.Error.Message}");
            bool worth = done.Error == null && KwFarMesh.Triangles(done.Result) is int left && left > 0 && left < triangles * Worth;
            made[mesh] = worth ? Written(done.Result, mesh.name) : null;
            if (!askers.TryGetValue(mesh, out List<KwFarLook> looks))
                return;
            askers.Remove(mesh);
            foreach (KwFarLook look in looks)
            {
                if (look != null)
                    look.Lay();
            }
        }

        private static Mesh Written(KwHoleMesh thin, string name)
        {
            Mesh mesh = new Mesh { name = name + "_far" };
            KwHoleMeshes.Write(thin, mesh);
            mesh.UploadMeshData(true);
            return mesh;
        }
    }
}
