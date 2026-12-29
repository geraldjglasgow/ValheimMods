using System.Collections.Generic;
using EliteBuildingPieces.Kit;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Grounds
{
    /// <summary>One hook on a zip line's rope, its wheel's whirr with it.</summary>
    public sealed class ZipHook : MonoBehaviour
    {
        private AudioSource whirr;
        private Vector3 last;

        /// <summary>Its rider; null at rest.</summary>
        public Player Rider { get; set; }

        private void Start() => whirr = LentSound.Wheels(transform, 1.5f, 30f);

        /// <summary>Puts it at a point of the rope; it sounds as fast as it goes.</summary>
        public void Put(Vector3 at, Quaternion turn)
        {
            float pace = Time.deltaTime > 0f && Rider != null ? (at - last).magnitude / Time.deltaTime : 0f;
            last = at;
            transform.SetPositionAndRotation(at, turn);
            LentSound.Toward(whirr, Mathf.Clamp01(pace / 10f) * 0.6f, Time.deltaTime * 2f);
        }
    }

    /// <summary>
    /// The hooks of a zip line on a player's own game: one waits at the top, and each player who hangs on the line (read from their
    /// ZDO, <see cref="ZipRide.Riding"/>) has one over their head, wherever the game shows them. Riders are looked for four times
    /// a second; between that nothing is done while nobody rides.
    /// </summary>
    public sealed class ZipHooks : MonoBehaviour
    {
        private const float Every = 0.25f, Near = 1.4f, Rest = 0.55f;
        private static readonly List<MeshPart> parts = new List<MeshPart>();
        private static readonly List<Mesh> meshes = new List<Mesh>();

        private readonly List<ZipHook> riding = new List<ZipHook>(), spare = new List<ZipHook>();
        private ZipLine line;
        private Quaternion turn;
        private float next;

        public void Hang(ZipLine on)
        {
            (line, turn) = (on, Quaternion.LookRotation(on.Way));
            Make().Put(on.Rope(Rest / on.Run), turn);
        }

        private void Update()
        {
            if (Time.time >= next)
            {
                next = Time.time + Every;
                Look();
            }
            for (int i = riding.Count - 1; i >= 0; i--)
                Follow(i);
        }

        private void Look()
        {
            foreach (Player player in Player.GetAllPlayers())
            {
                if (player != null && player.m_nview.IsValid() && player.m_nview.GetZDO().GetBool(ZipRide.Riding) && On(player, out _) && !riding.Exists(h => h.Rider == player))
                    Take(player);
            }
        }

        private void Take(Player player)
        {
            ZipHook hook = spare.Count > 0 ? spare[spare.Count - 1] : Make();
            spare.Remove(hook);
            hook.Rider = player;
            hook.gameObject.SetActive(true);
            riding.Add(hook);
        }

        private void Follow(int i)
        {
            ZipHook hook = riding[i];
            Player player = hook.Rider;
            if (player != null && player.m_nview.IsValid() && player.m_nview.GetZDO().GetBool(ZipRide.Riding) && On(player, out float along))
            {
                hook.Put(line.Rope(along), turn);
                return;
            }
            hook.Rider = null;
            hook.gameObject.SetActive(false);
            riding.RemoveAt(i);
            spare.Add(hook);
        }

        // Whether a player hangs on this line and not on another, and where.
        private bool On(Player player, out float along)
        {
            Vector3 feet = player.transform.position;
            along = Mathf.Clamp01(Vector3.Dot(feet - line.A, line.Way) / line.Run);
            return (line.Rope(along) + Vector3.down * ZipPostShape.Hang - feet).sqrMagnitude < Near * Near;
        }

        // The hook's meshes are made once for all lines.
        private ZipHook Make()
        {
            if (meshes.Count == 0 || meshes[0] == null)
            {
                parts.Clear();
                meshes.Clear();
                Shape shape = new Shape("ebp_zip_hook", Kit.Frame.Identity, new System.Random(3));
                ZipPostShape.Hook(shape);
                parts.AddRange(shape.Parts);
                foreach (MeshPart part in parts)
                    meshes.Add(part.ToMesh("ebp_zip_hook_" + part.Look.Material));
            }
            GameObject hook = new GameObject("ebp_zip_hook");
            hook.transform.SetParent(transform, false);
            for (int i = 0; i < parts.Count; i++)
            {
                GameObject child = new GameObject(parts[i].Look.Material);
                child.transform.SetParent(hook.transform, false);
                child.AddComponent<MeshFilter>().sharedMesh = meshes[i];
                child.AddComponent<MeshRenderer>().sharedMaterial = LinePrefabs.Materials.New(parts[i].Look);
            }
            return hook.AddComponent<ZipHook>();
        }
    }
}
