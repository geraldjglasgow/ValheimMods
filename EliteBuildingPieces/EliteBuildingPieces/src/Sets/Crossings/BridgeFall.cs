using System.Collections.Generic;
using EliteBuildingPieces.Kit;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Crossings
{
    /// <summary>
    /// What a bridge breaks into: loose planks along its whole length instead of one stiff 30 m piece. They wait switched
    /// off under the bridge as its fragment root; the game throws them on every peer when the bridge goes.
    /// </summary>
    public static class BridgeFall
    {
        private const int Most = 24;

        public static GameObject Prepare(Transform bridge, BridgeSpec spec)
        {
            GameObject root = new GameObject("ebp_fall") { layer = bridge.gameObject.layer };
            root.SetActive(false);
            root.transform.SetParent(bridge, false);
            Shape s = new Shape("plank", Kit.Frame.Identity, new System.Random(1));
            s.Box(Kit.Frame.Identity, new Vector3(BridgeShape.HalfWide * 2f, 0.07f, 0.27f), Swatches.Plank, 0);
            Mesh plank = s.Parts[0].ToMesh("ebp_bridge_plank");
            Material material = BridgePrefab.Materials.New(Looks.Planks);
            List<Kit.Frame> places = BridgeShape.PlankPlaces(spec, out _);
            int step = Mathf.Max(1, Mathf.CeilToInt((float)places.Count / Most));
            for (int i = 0; i < places.Count; i += step)
                Lay(root, places[i], plank, material);
            return root;
        }

        private static void Lay(GameObject root, Kit.Frame at, Mesh plank, Material material)
        {
            GameObject part = new GameObject("plank") { layer = root.layer };
            part.transform.SetParent(root.transform, false);
            part.transform.localPosition = at.Origin;
            part.transform.localRotation = at.Rotation;
            part.AddComponent<MeshFilter>().sharedMesh = plank;
            part.AddComponent<MeshRenderer>().sharedMaterial = material;
        }
    }
}
