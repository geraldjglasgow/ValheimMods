using HarmonyLib;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Doors
{
    /// <summary>
    /// Lifts a trapdoor's hatch to the state the game's Door gives it: 0 shut, anything else open. A door opens away from its
    /// user; a hatch always opens upward, clear of the ladder and of whoever stands on it. The Door does the rest (the
    /// use key, the ward check, sounds, the state in the ZDO). SetState runs on every peer, the dedicated server included,
    /// so the hatch's collider is the same floor, or the same hole, for everyone. Switched off while the hatch rests; one
    /// that loads open is open at once.
    /// </summary>
    public sealed class Hatch : MonoBehaviour
    {
        // Upright, so an open hatch keeps within its own 2 m.
        private const float OpenAngle = 90f, Speed = OpenAngle / 0.7f;

        private Transform leaf;
        private float angle, target;
        private bool shown;

        private void Awake()
        {
            enabled = false;
            leaf = transform.Find(Trapdoor.Leaf);
            // A ghost is held up by its lowest collider: by the ladder it could never be laid level with a floor.
            bool built = TryGetComponent(out ZNetView view) && view.GetZDO() != null;
            Transform ladder = transform.Find(Trapdoor.Ladder);
            if (ladder == null)
                return;
            foreach (Collider solid in ladder.GetComponentsInChildren<Collider>(true))
                solid.enabled = built;
        }

        public void Follow(bool open)
        {
            target = open ? OpenAngle : 0f;
            if (!shown)
            {
                shown = true;
                Turn(target);
            }
            enabled = angle != target;
        }

        private void Update()
        {
            Turn(Mathf.MoveTowards(angle, target, Speed * Time.deltaTime));
            enabled = angle != target;
        }

        private void Turn(float degrees)
        {
            angle = degrees;
            if (leaf != null)
                leaf.localRotation = Quaternion.Euler(degrees, 0f, 0f);
        }

        /// <summary>On the prefab, once, on every peer.</summary>
        public static void Dress(GameObject piece)
        {
            piece.GetComponent<WearNTear>().m_comOffset = Vector3.zero;
            piece.AddComponent<Hatch>();
            piece.transform.Find(Trapdoor.Ladder).gameObject.AddComponent<HatchLadder>();
        }
    }

    /// <summary>Hands each state the game's Door shows to the door's <see cref="Hatch"/>, if it has one.</summary>
    [HarmonyPatch(typeof(Door), nameof(Door.SetState))]
    public static class HatchPatch
    {
        [HarmonyPostfix]
        private static void Postfix(Door __instance, int state)
        {
            if (__instance.TryGetComponent(out Hatch hatch))
                hatch.Follow(state != 0);
        }
    }
}
