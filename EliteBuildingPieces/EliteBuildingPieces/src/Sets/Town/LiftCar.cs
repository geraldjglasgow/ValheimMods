using System;
using EliteBuildingPieces.Sets.Castle;
using UnityEngine;
using UnityEngine.Rendering;

namespace EliteBuildingPieces.Sets.Town
{
    /// <summary>
    /// Moves a lift's platform along its run on every peer, a dedicated server included: whoever owns a player, an animal or a
    /// cart on it carries that one with its own copy of the platform, and all copies stand at the same height. The platform
    /// is a resting body moved by the physics, which lifts what stands on it as the game's own ships do. It keeps
    /// its own clock, drawn softly to the world's, whose corrections would jolt it. Switched off while it rests.
    /// </summary>
    public sealed class LiftCar : MonoBehaviour
    {
        // Metres a second it may make up for: never faster, so nobody is thrown off by a late message.
        private const float CatchUp = 2.4f;
        private const int Rest = 5;
        private const string StartSound = "sfx_catapult_legs_up", StopSound = "sfx_catapult_legs_down";

        private Transform platform, slings;
        private Rigidbody body;
        private LiftRope rope;
        private LiftHead head;
        private double clock;
        private float half;
        private int rested;
        private bool placed, screen;

        public LiftRun Run { get; private set; }

        /// <summary>How far the platform is up now, in metres.</summary>
        public float Height { get; private set; }

        /// <summary>It stands still where it was sent.</summary>
        public bool Settled => !enabled;

        private void Awake()
        {
            enabled = false;
            platform = transform.Find(LiftShape.Platform);
            slings = platform.Find(LiftShape.Slings);
            half = GetComponent<Lift>().m_half;
            body = platform.GetComponent<Rigidbody>();
            if (body != null)
                body.interpolation = RigidbodyInterpolation.Interpolate;
        }

        private void OnDestroy() => rope?.Drop();

        /// <summary>A run from the ZDO. The first one puts the platform where it is by now; every other sets it going.</summary>
        public void Follow(LiftRun run)
        {
            if (placed && run.Same(Run))
                return;
            Run = run;
            if (placed && run.From != run.To)
                CastleSound.Play(StartSound, platform.position);
            if (!placed)
            {
                (placed, clock) = (true, ZNet.instance.GetTimeSeconds());
                screen = SystemInfo.graphicsDeviceType != GraphicsDeviceType.Null;
                rope = screen ? new LiftRope(platform.Find(LiftShape.Rope)) : null;
                Height = run.At(clock);
                platform.localPosition = new Vector3(0f, Height, 0f);
                Hang();
            }
            (enabled, rested) = (true, 0);
        }

        /// <summary>The head it hangs from now, if any; without one it has no ropes.</summary>
        public void Rig(LiftHead over)
        {
            if (over == head && slings.gameObject.activeSelf == (head != null))
                return;
            head = over;
            Hang();
        }

        private void FixedUpdate()
        {
            double now = ZNet.instance.GetTimeSeconds();
            clock += Time.fixedDeltaTime;
            clock = Math.Abs(now - clock) > 1.0 ? now : clock + (now - clock) * 0.05;
            float target = Run.At(clock);
            Height = Mathf.MoveTowards(Height, target, CatchUp * Time.fixedDeltaTime);
            body.MovePosition(transform.TransformPoint(0f, Height, 0f));
            LiftRiders.Ease(this, half);
            if (clock < Run.End || Height != target)
                return;
            // A few steps more, until the drawn platform has caught up with the moved one.
            if (rested++ == 0 && Run.From != Run.To)
                CastleSound.Play(StopSound, platform.position);
            enabled = rested < Rest;
        }

        private void LateUpdate()
        {
            Hang();
            if (screen)
                LiftRiders.Stand(this, half, platform.position.y + LiftShape.Top);
        }

        private void Hang()
        {
            slings.gameObject.SetActive(head != null);
            if (head != null)
                head.Turn(Height);
            rope?.Show(head != null ? head.Hoist : (Vector3?)null);
        }
    }
}
