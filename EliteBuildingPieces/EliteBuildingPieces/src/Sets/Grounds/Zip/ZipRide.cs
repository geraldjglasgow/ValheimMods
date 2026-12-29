using UnityEngine;

namespace EliteBuildingPieces.Sets.Grounds
{
    /// <summary>
    /// The local player's ride down a zip line. The game holds them to a moving point the way it holds a player to a ship's mast
    /// (<see cref="Player.AttachStart"/>), so its own sync shows everybody else where on the line they are; nothing else is
    /// sent but a word in the player's own ZDO that they hang on one (<see cref="Riding"/>). Steering goes to this ride
    /// while it lasts, so walking keys do nothing and jump lets go, with the speed they had. At the end they are set on their feet
    /// at the lower post; and whatever they run into on the way ends the ride there.
    /// </summary>
    public sealed class ZipRide : MonoBehaviour, IDoodadController
    {
        /// <summary>Set in the ZDO of a player who hangs on a zip line.</summary>
        public static readonly int Riding = "ebp_zip".GetStableHashCode();

        private const string Holding = "attach_mast";

        // Metres a second (and a second again): the pull of the slope, what the rope and the air take, the slowest, the fastest, the brake at the end.
        private const float Pull = 9.81f, Rub = 0.045f, Air = 0.011f, Slowest = 2.2f, Fastest = 20f, Brake = 9f;
        private const float StartOff = 0.75f, EndOff = 1.3f, Bump = 0.45f;
        private static ZipRide mine;

        private Player me;
        private ZipLine line;
        private float along, speed;
        private bool armed, over;

        public static void Begin(Player player, ZipLine line)
        {
            if (mine != null || player != Player.m_localPlayer || player.IsAttached() || player.IsDead() || player.IsTeleporting() || player.InBed() || player.GetDoodadController() != null || Pulls(player))
                return;
            GameObject point = new GameObject("ebp_zip_rider");
            point.transform.SetParent(line.transform, false);
            mine = point.AddComponent<ZipRide>();
            (mine.me, mine.line, mine.along, mine.speed) = (player, line, StartOff, Slowest);
            mine.armed = player.GetRightItem() != null || player.GetLeftItem() != null;
            mine.Place();
            player.StopEmote();
            player.AttachStart(point.transform, null, true, false, false, Holding, Vector3.zero);
            player.StartDoodadControl(mine);
            player.m_nview.GetZDO().Set(Riding, true);
        }

        // A cart would come along on its pole.
        private static bool Pulls(Player player)
        {
            foreach (Vagon cart in Vagon.m_instances)
            {
                if (cart != null && cart.IsAttached(player))
                    return true;
            }
            return false;
        }

        private bool Holds => me != null && me == Player.m_localPlayer && !me.IsDead() && !me.IsTeleporting() && me.m_attached && me.m_attachPoint == transform && line != null;

        private void Place() => transform.SetPositionAndRotation(line.Rope(along / line.Run) + Vector3.down * ZipPostShape.Hang, Quaternion.LookRotation(line.Way));

        // Every frame, not every physics step: at 20 m/s a step is 40 cm.
        private void Update()
        {
            if (over)
                return;
            if (!Holds)
            {
                End(Vector3.zero);
                return;
            }
            float dt = Time.deltaTime, left = line.Run - EndOff - along;
            Vector3 slope = (line.Rope((along + 0.5f) / line.Run) - line.Rope((along - 0.5f) / line.Run)).normalized;
            float gain = Pull * (-slope.y - Rub * new Vector2(slope.x, slope.z).magnitude) - Air * speed * speed;
            speed = Mathf.Clamp(speed + gain * dt, Slowest, Mathf.Min(Fastest, Mathf.Sqrt(2f * Brake * Mathf.Max(left, 0f)) + 1f));
            if (left <= 0.02f)
                End(Vector3.zero);
            else if (Bumps(slope))
                End(slope * -1.5f);
            else
            {
                along += Mathf.Min(speed * new Vector2(slope.x, slope.z).magnitude * dt, left);
                Place();
            }
        }

        // Something built or grown into the way since the line was hung.
        private bool Bumps(Vector3 slope)
        {
            if (along < StartOff + 1.5f || along > line.Run - EndOff - 1.5f)
                return false;
            return Physics.SphereCast(transform.position + Vector3.up * 1.1f, 0.3f, slope, out _, speed * Time.deltaTime + Bump, ZipPlan.Solid, QueryTriggerInteraction.Ignore);
        }

        // Off the line where they are, with this speed; the height they came from does not count, only what they fall from here.
        private void End(Vector3 push)
        {
            if (over)
                return;
            over = true;
            if (mine == this)
                mine = null;
            if (me != null)
                Release(push);
            Destroy(gameObject);
        }

        private void Release(Vector3 push)
        {
            if (ReferenceEquals(me.m_doodadController, this))
                me.m_doodadController = null;
            if (me.m_attached && me.m_attachPoint == transform)
                me.AttachStop();
            if (me.m_nview.IsValid())
                me.m_nview.GetZDO().Set(Riding, false);
            if (me.IsDead())
                return;
            me.transform.rotation = Quaternion.Euler(0f, me.transform.eulerAngles.y, 0f);
            me.m_maxAirAltitude = me.transform.position.y;
            me.m_body.linearVelocity = push;
            if (armed && !me.IsAttached())
                me.ShowHandItems(false, false);
        }

        // The line went (taken down, unloaded) with the rider on it.
        private void OnDestroy() => End(Vector3.zero);

        // ---- The game's controller: asked while it lasts, told when jump, an attack or the use key ends it ----

        public void OnUseStop(Player player)
        {
            if (!over && line != null)
                End(line.Way * speed);
        }

        public void ApplyControlls(Vector3 moveDir, Vector3 lookDir, bool run, bool autoRun, bool block)
        {
        }

        public Component GetControlledComponent() => this;

        public Vector3 GetPosition() => transform.position;

        public bool IsValid() => this != null && !over;
    }
}
