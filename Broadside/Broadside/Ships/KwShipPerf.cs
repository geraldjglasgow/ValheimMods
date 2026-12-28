using System.Collections.Generic;
using UnityEngine;

namespace Broadside
{
    /// <summary>
    /// <c>kwship perf</c> (a cheat, as <c>kwship clear</c>): every launched ship within <see cref="Reach"/> m told in the
    /// console, its colliders (its own boxes, items' separate floors, its fittings' and rig's, its riders'), its renderers
    /// and how many are drawn now, its triangles at full detail, its riders and its sails; then, counted over the next
    /// <see cref="Seconds"/> s, the frame's length and how much of it the mod's steady work took (<see cref="KwPerfClock"/>).
    /// To measure the same ship before and after a change. This player's own game only.
    /// </summary>
    public sealed class KwShipPerf : MonoBehaviour
    {
        private const float Reach = 200f, Seconds = 5f;
        private Terminal? console;
        private float until, began;
        private int frames;

        /// <summary>The ships near told now, the time counted from now and told when done.</summary>
        public static void Tell(Terminal? console, Vector3 from)
        {
            int ships = 0;
            foreach (KwShipRiders ship in KwShipRiders.Loaded)
            {
                if (ship == null || (ship.transform.position - from).sqrMagnitude > Reach * Reach)
                    continue;
                ships++;
                console?.AddString(Of(ship));
            }
            console?.AddString(ships == 0 ? $"No launched ship within {Reach:0} m." : $"Counting the time for {Seconds:0} s...");
            if (ships == 0 || FindAnyObjectByType<KwShipPerf>() != null)
                return;
            KwShipPerf perf = new GameObject("Broadside_Perf").AddComponent<KwShipPerf>();
            (perf.console, perf.began, perf.until) = (console, Time.realtimeSinceStartup, Time.realtimeSinceStartup + Seconds);
            KwPerfClock.Count(true);
        }

        private void Update()
        {
            frames++;
            float now = Time.realtimeSinceStartup;
            if (now < until)
                return;
            KwPerfClock.Count(false);
            double each = 1.0 / frames;
            console?.AddString($"A frame {(now - began) * 1000.0 * each:0.00} ms over {frames}: riders {KwPerfClock.Ms(KwPerfClock.Riders) * each:0.000} ms, " +
                $"parked riders {KwPerfClock.Ms(KwPerfClock.Parked) * each:0.000} ms, sails {KwPerfClock.Ms(KwPerfClock.Sails) * each:0.000} ms " +
                $"(their cloth {KwPerfClock.Ms(KwPerfClock.Cloth) * each:0.000} ms on its own thread)");
            Destroy(gameObject);
        }

        private void OnDestroy() => KwPerfClock.Count(false);

        // One ship in a few lines.
        private static string Of(KwShipRiders ship)
        {
            Transform root = ship.transform;
            int boxes = Count(root.Find(KwShipPrefab.Colliders)), floors = Count(root.Find("ship/" + KwShipItemFloors.Name)), all = Count(root), riders = 0;
            foreach (KwShipRider rider in ship.Riders)
                riders += rider != null ? Count(rider.transform) : 0;
            (int renderers, int drawn, long triangles) = Drawn(root);
            KwShipName? name = ship.GetComponent<KwShipName>();
            string away = ship.TryGetComponent(out KwShipFar far) && far.Away ? ", drawn as from far off" : "";
            return $"Ship {(name != null && name.Name.Length > 0 ? name.Name : "without a name")} at {root.position:0}{away}: {all} colliders ({boxes} boxes, {floors} floors for items, {riders} on riders, " +
                $"{all - boxes - floors - riders} others); {renderers} renderers, {drawn} drawn now, {triangles} triangles at full detail; " +
                $"{ship.Riders.Count} riders, {root.GetComponentsInChildren<KwSailMotion>().Length} sails";
        }

        private static int Count(Transform? under)
        {
            int count = 0;
            foreach (Collider collider in under != null ? under.GetComponentsInChildren<Collider>() : new Collider[0])
                count += collider.enabled ? 1 : 0;
            return count;
        }

        // Every renderer switched on, those on a camera now, and the triangles of their meshes (a far stand-in's left out).
        private static (int All, int Drawn, long Triangles) Drawn(Transform root)
        {
            int all = 0, drawn = 0;
            long triangles = 0;
            foreach (Renderer renderer in root.GetComponentsInChildren<Renderer>())
            {
                if (!renderer.enabled || KwFarLook.Copied(renderer))
                    continue;
                all++;
                drawn += renderer.isVisible && !renderer.forceRenderingOff ? 1 : 0;
                Mesh? mesh = renderer.TryGetComponent(out MeshFilter filter) ? filter.sharedMesh : null;
                for (int s = 0; mesh != null && s < mesh.subMeshCount; s++)
                    triangles += mesh.GetIndexCount(s) / 3;
            }
            return (all, drawn, triangles);
        }
    }
}
