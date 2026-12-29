using UnityEngine;

namespace EliteBuildingPieces.Sets.Grounds
{
    /// <summary>
    /// What a ferry looks and sounds like on a player's own game: its rope from the first post through the raft's two rings to the
    /// second, drawn again only when the raft has moved, and the water at its logs while it goes. Beside the raft, not under
    /// it: the rope does not travel.
    /// </summary>
    public sealed class FerryLook : MonoBehaviour
    {
        private const int Side = 12;
        private const float Wide = 0.075f, Moved = 0.0001f, Loud = 0.4f;

        private readonly Vector3[] points = new Vector3[Side * 2];
        private FerryRaft raft;
        private LineRenderer rope;
        private AudioSource lapping, creak;
        private Vector3 drawn;

        public static void Make(FerryRaft raft)
        {
            FerryLook look = raft.gameObject.AddComponent<FerryLook>();
            look.raft = raft;
            look.rope = LineShow.Rope(new GameObject("ebp_ferry_rope"), Wide, Side * 2);
            look.lapping = LentSound.Loop(LentSound.Raft, LentSound.Lapping, raft.transform, Vector3.zero, 0.95f, 22f);
            look.creak = LentSound.Loop(LentSound.Raft, LentSound.Creak, raft.transform, Vector3.up, 0.85f, 18f);
            look.Draw();
        }

        private void LateUpdate()
        {
            if ((transform.position - drawn).sqrMagnitude > Moved)
                Draw();
            float loud = Mathf.Clamp01(raft.Velocity.magnitude / FerryCourse.Speed) * Loud, step = Time.deltaTime * 0.8f;
            LentSound.Toward(lapping, loud, step);
            LentSound.Toward(creak, loud, step);
        }

        private void Draw()
        {
            drawn = transform.position;
            float water = ZoneSystem.instance.m_waterLevel;
            Vector3 tie = Vector3.up * FerryPostShape.Tie;
            Vector3 near = transform.TransformPoint(new Vector3(RaftShape.RopeSide, RaftShape.RopeHigh, -RaftShape.RingZ));
            Vector3 far = transform.TransformPoint(new Vector3(RaftShape.RopeSide, RaftShape.RopeHigh, RaftShape.RingZ));
            for (int i = 0; i < Side; i++)
            {
                float along = (float)i / (Side - 1);
                points[i] = FerryPlan.Hang(raft.A + tie, near, along, water);
                points[Side + i] = FerryPlan.Hang(far, raft.B + tie, along, water);
            }
            rope.SetPositions(points);
        }

        private void OnDestroy()
        {
            if (rope != null)
                Destroy(rope.gameObject);
        }
    }
}
