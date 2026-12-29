using EliteBuildingPieces.Kit;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Crossings
{
    /// <summary>
    /// The light swing of a bridge somebody walks on: its look rolls a degree round the line between its posts, so its ends
    /// stay tied and its middle swings the most. Only for the eye, on each player's own screen; what is walked on never
    /// moves. It looks for walkers four times a second, near the camera only, and does nothing while nobody walks.
    /// </summary>
    public sealed class BridgeSway : MonoBehaviour
    {
        private const float LookEvery = 0.25f, Near = 60f, Angle = 1f, Speed = 2.3f, Rise = 1.2f, Settle = 0.35f;

        private BridgeSpec spec;
        private Transform fresh, worn;
        private Vector3 line;
        private float nextLook, share, target, phase;

        private void Start()
        {
            spec = GetComponent<RopeBridge>().Spec;
            (fresh, worn) = (transform.Find(PieceModel.NewName), transform.Find(PieceModel.WornName));
            line = (spec.B - spec.A).normalized;
        }

        private void Update()
        {
            if (Time.time >= nextLook)
            {
                nextLook = Time.time + LookEvery;
                target = Walked() ? 1f : 0f;
            }
            if (share <= 0f && target <= 0f)
                return;
            share = Mathf.MoveTowards(share, target, Time.deltaTime * (target > share ? Rise : Settle));
            phase = share > 0f ? phase + Time.deltaTime * Speed : 0f;
            Quaternion roll = Quaternion.AngleAxis(Mathf.Sin(phase) * Angle * share, line);
            (fresh.localRotation, worn.localRotation) = (roll, roll);
        }

        private bool Walked()
        {
            Camera eye = Utils.GetMainCamera();
            if (eye == null || (eye.transform.position - transform.position).sqrMagnitude > Near * Near)
                return false;
            foreach (Character one in Character.GetAllCharacters())
            {
                if (one != null && On(transform.InverseTransformPoint(one.transform.position)) && one.GetVelocity().sqrMagnitude > 0.5f)
                    return true;
            }
            return false;
        }

        private bool On(Vector3 foot)
        {
            float along = foot.z / spec.Run + 0.5f;
            return along > 0f && along < 1f && Mathf.Abs(foot.x) < 1.2f && Mathf.Abs(foot.y - spec.At(along, 0f, BridgeShape.Deck).y) < 0.5f;
        }
    }
}
