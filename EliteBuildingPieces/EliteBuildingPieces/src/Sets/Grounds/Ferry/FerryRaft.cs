using System.Collections.Generic;
using EliteBuildingPieces.Sets.Crossings;
using Translations;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Grounds
{
    /// <summary>
    /// The ferry's raft. A player on it pulls it along its rope, the way they look, with the use key held or pressed again and
    /// again; from either post it can be called. Those are asks to its owner, who alone changes its course
    /// (<see cref="FerryCourse"/>); every peer moves its own raft along that. It has a body without weight of its own that is
    /// moved, not pushed, so what lies on it is carried by its friction, and whoever stands on it by the speed it says it has
    /// (<see cref="FerryRidePatch"/>); the game then shows a rider at a place on the raft to everybody else.
    /// </summary>
    public sealed class FerryRaft : HungLine, Hoverable, Interactable
    {
        private const string Go = "EBP_FerryGo";
        private const float PullLong = 1.5f, Ease = 0.3f, Fastest = 4f, Jump = 8f, Far = 90f, Aboard = 2.6f, Most = 0.5f;
        private static readonly List<FerryRaft> rafts = new List<FerryRaft>();

        private Rigidbody body;
        private FerryCourse course;
        private Vector3 way, start;
        private float at, pace, up, rise;

        /// <summary>How fast it goes over the water, for those on it.</summary>
        public Vector3 Velocity => way * pace;

        /// <summary>The raft this body is; null for any other.</summary>
        public static FerryRaft Of(Rigidbody body)
        {
            foreach (FerryRaft raft in rafts)
            {
                if (ReferenceEquals(raft.body, body))
                    return raft;
            }
            return null;
        }

        public static bool Any => rafts.Count > 0;

        protected override void Awake()
        {
            base.Awake();
            body = GetComponent<Rigidbody>();
            if (!Here)
                return;
            rafts.Add(this);
            View.Register<float, bool>(Go, RPC_Go);
        }

        protected override void OnDestroy()
        {
            base.OnDestroy();
            rafts.Remove(this);
        }

        protected override void Make(ZDO zdo)
        {
            GetComponent<Piece>().m_resources = LinePlan.Requirements(FerryPlan.CostOf(Utils.DistanceXZ(A, B)));
            course = new FerryCourse(zdo);
            way = new Vector3(B.x - A.x, 0f, B.z - A.z).normalized;
            start = A - Vector3.Cross(Vector3.up, way) * RaftShape.RopeSide;
            (at, up) = (course.Now(), ZoneSystem.instance.m_waterLevel);
            transform.SetPositionAndRotation(Place(), Quaternion.LookRotation(way));
            (body.position, body.rotation) = (transform.position, transform.rotation);
            if (!RopeBridge.Headless)
                FerryLook.Make(this);
        }

        private Vector3 Place() => new Vector3(start.x + way.x * at, up, start.z + way.z * at);

        private void FixedUpdate()
        {
            if (course == null || !Here)
                return;
            float dt = Time.fixedDeltaTime, want = course.Now();
            if (Mathf.Abs(want - at) > Jump)
                (at, pace) = (want, 0f);
            else if (at != want || pace != 0f)
                at = Settled(Mathf.SmoothDamp(at, want, ref pace, Ease, Fastest, dt), want);
            Float(dt);
            Vector3 place = Place();
            if ((place - body.position).sqrMagnitude > 0.0000001f)
                body.MovePosition(place);
        }

        private float Settled(float next, float want)
        {
            if (Mathf.Abs(next - want) > 0.002f || Mathf.Abs(pace) > 0.01f)
                return next;
            pace = 0f;
            return want;
        }

        // Up and down with the waves where somebody sees it, a little less than they go; still for nobody.
        private void Float(float dt)
        {
            float calm = ZoneSystem.instance.m_waterLevel, target = calm;
            Player me = Player.m_localPlayer;
            if (me != null && (me.transform.position - body.position).sqrMagnitude < Far * Far)
            {
                float level = Floating.GetLiquidLevel(new Vector3(body.position.x, calm - 1f, body.position.z), 1f, LiquidType.Water);
                if (level > calm - 50f)
                    target = calm + Mathf.Clamp((level - calm) * 0.6f, -Most, Most);
            }
            up = Mathf.SmoothDamp(up, target, ref rise, 0.5f, 2f, dt);
        }

        /// <summary>Whether somebody is on it (or in a jump over it).</summary>
        public bool Carries(Vector3 feet)
        {
            Vector3 p = transform.InverseTransformPoint(feet);
            return Mathf.Abs(p.x) < RaftShape.HalfWide + 0.25f && Mathf.Abs(p.z) < RaftShape.HalfLong + 0.25f && p.y > RaftShape.Deck - 0.3f && p.y < RaftShape.Deck + Aboard;
        }

        // ---- The use key: on the raft, and at its posts ----

        public string GetHoverName() => Lang.Get("ebp_grounds_raft");

        public float GetHoverOffset() => 0f;

        public string GetHoverText()
        {
            Player me = Player.m_localPlayer;
            if (course == null || me == null)
                return "";
            string text = Carries(me.transform.position) ? LinePost.Key("$KEY_Use") + Lang.Get("ebp_grounds_raft_pull") : Lang.Get("ebp_grounds_raft_aboard");
            return Localization.instance.Localize(GetHoverName() + "\n" + text);
        }

        public bool Interact(Humanoid user, bool hold, bool alt)
        {
            if (course == null || !Here || !(user is Player player))
                return false;
            if (!Carries(player.transform.position))
            {
                if (!hold)
                    player.Message(MessageHud.MessageType.Center, Lang.Get("ebp_grounds_raft_aboard"));
                return false;
            }
            View.InvokeRPC(Go, Vector3.Dot(player.GetLookDir(), way) >= 0f ? 1f : -1f, false);
            return !hold;
        }

        public bool UseItem(Humanoid user, ItemDrop.ItemData item) => false;

        // Its owner: a pull on the rope, or all the way to a post that called it.
        private void RPC_Go(long sender, float to, bool all)
        {
            if (Here && View.IsOwner() && course != null)
                course.Pull(Mathf.Sign(to) * (all ? course.High : PullLong));
        }

        private bool Waits(Vector3 post) => Mathf.Abs(course.Now() - (Same(post, A) ? course.Low : course.High)) < 0.3f;

        public override string PostText(Vector3 post) => course == null ? ""
            : Waits(post) ? Lang.Get("ebp_grounds_raft_here") : LinePost.Key("$KEY_Use") + Lang.Get("ebp_grounds_raft_call");

        public override bool UseFrom(Vector3 post, Player player)
        {
            if (course == null || Waits(post))
                return false;
            foreach (Player other in Player.GetAllPlayers())
            {
                if (other == null || other == player || !Carries(other.transform.position))
                    continue;
                player.Message(MessageHud.MessageType.Center, Lang.Get("ebp_grounds_raft_taken"));
                return false;
            }
            View.InvokeRPC(Go, Same(post, A) ? -1f : 1f, true);
            return true;
        }
    }
}
