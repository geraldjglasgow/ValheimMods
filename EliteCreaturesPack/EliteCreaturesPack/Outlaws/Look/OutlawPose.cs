using EliteCreaturesPack.Core;
using EliteCreaturesPack.Outlaws.Build;
using EliteCreaturesPack.Outlaws.Data;
using EliteCreaturesPack.Outlaws.Fight;
using UnityEngine;

namespace EliteCreaturesPack.Outlaws.Look
{
    /// <summary>
    /// Moves an outlaw's visible bones, on every peer that draws, from what that peer already knows: his attack clock,
    /// whether he staggers, and how fast he goes. In the water and in the air he moves as the game's player does: the
    /// creature's hidden animator plays the player's clips on the same bones, and <see cref="OutlawBorrow"/> takes the
    /// pose from it. Each change of clip is blended from the pose on screen.
    /// </summary>
    public sealed class OutlawPose : MonoBehaviour
    {
        private const float Fade = 0.16f, AirDelay = 0.3f;

        private OutlawBody body = null!;
        private Animator game = null!;
        private Renderer skin = null!;
        private Transform[] bones = null!;
        private OutlawBorrow borrow = null!;
        private OutlawBow? bow;
        private Quaternion[] was = null!;
        private Vector3 wasHips, last;
        private string clip = "";
        private float clock, fading, speed, inAir;

        private void Start()
        {
            body = GetComponent<OutlawBody>();
            Transform visual = transform.Find("Visual"), rig = visual.Find(OutlawLook.Rig);
            if (rig == null)
            {
                enabled = false;
                return;
            }
            game = visual.GetComponent<Animator>();
            bones = OutlawLook.Bones(body.File, rig);
            skin = rig.Find("body").GetComponent<Renderer>();
            borrow = new OutlawBorrow(body.File, visual, bones);
            bow = OutlawBow.Of(body.File, rig);
            (was, last) = (new Quaternion[bones.Length], transform.position);
            Keep();
        }

        private void OnDestroy() => bow?.Drop();

        private void LateUpdate() => SafeCall.Run("outlaw pose", static pose => pose.Step(Time.deltaTime), this);

        private void Step(float dt)
        {
            if (dt <= 0f)
            {
                return;
            }
            Vector3 way = transform.position - last;
            last = transform.position;
            way.y = 0f;
            speed = Mathf.Lerp(speed, way.magnitude / dt, 1f - Mathf.Exp(-10f * dt));
            inAir = game.GetBool("onGround") || body.Attacking ? 0f : inAir + dt;
            string next = Pick();
            if (next != clip)
            {
                Keep();
                (clip, clock, fading) = (next, 0f, Fade);
            }
            clock += dt * Pace();
            fading -= dt;
            if (skin.isVisible)
            {
                Draw();
            }
        }

        private string Pick()
        {
            if (body.Human.IsStaggering())
            {
                return "stagger";
            }
            if (body.Attacking)
            {
                return body.Strike!.Clip;
            }
            if (inAir > AirDelay || body.Human.IsSwimming())
            {
                return "";
            }
            // apart by a little, so a speed on the line does not flicker between the two
            float run = clip == "run" ? 1.6f : 2.1f, walk = clip == "idle" ? 0.35f : 0.2f;
            return speed > run ? "run" : speed > walk ? "walk" : "idle";
        }

        /// <summary>Feet keep pace with the ground: the clip runs as much faster as he does.</summary>
        private float Pace()
        {
            if (clip != "walk" && clip != "run")
            {
                return 1f;
            }
            return Mathf.Clamp(speed / (body.File.Moves[clip].Speed * body.File.Size), 0.5f, 1.8f);
        }

        private void Keep()
        {
            for (int i = 0; i < bones.Length; i++)
            {
                was[i] = bones[i].localRotation;
            }
            wasHips = bones[0].localPosition;
        }

        private void Draw()
        {
            float share = fading > 0f ? Mathf.SmoothStep(0f, 1f, 1f - fading / Fade) : 1f;
            if (clip.Length == 0)
            {
                borrow.Take(was, wasHips, share);
                bow?.Rest();
                return;
            }
            OutlawMove move = body.File.Moves[clip];
            float time = body.Attacking && clip == body.Strike!.Clip ? body.Strike.ClipTime(body.Since) : clock;
            move.At(time, out int a, out int b, out float part);
            for (int i = 0; i < bones.Length; i++)
            {
                bones[i].localRotation = Quaternion.Slerp(was[i], Quaternion.Slerp(move.Turns[a][i], move.Turns[b][i], part), share);
            }
            bones[0].localPosition = Vector3.Lerp(wasHips, Vector3.Lerp(move.Hips[a], move.Hips[b], part), share);
            bow?.Draw(Mathf.Lerp(move.Draw[a], move.Draw[b], part), clip == "shoot" && time > move.Hit);
        }
    }
}
