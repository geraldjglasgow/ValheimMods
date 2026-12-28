using UnityEngine;

namespace Broadside
{
    /// <summary>
    /// A part of a decoration drawn moving on this screen only, nothing kept or sent: each frame while the camera is near and,
    /// for one that only moves with a ship, while it rides one; once a second it looks whether either is so. Off on a
    /// dedicated server and a placement ghost. A throw is reported once and stops it.
    /// </summary>
    public abstract class KwDecoMotion : MonoBehaviour
    {
        private const float Look = 1f;
        private System.Action? step;
        private float next;
        private bool near, failed;

        /// <summary>The part it moves.</summary>
        protected Transform Part { get; private set; } = null!;

        /// <summary>The part's name under the model.</summary>
        protected abstract string Node { get; }

        /// <summary>How near the camera has to be, metres.</summary>
        protected abstract float Near { get; }

        /// <summary>Whether it moves only aboard a launched ship.</summary>
        protected abstract bool Aboard { get; }

        private void Start()
        {
            ZNetView? view = GetComponent<ZNetView>();
            Transform? part = KwShipBody.Drawn && view != null && view.GetZDO() != null ? transform.Find(KwDecoModel.ModelName + "/" + Node) : null;
            enabled = part != null;
            if (part == null)
                return;
            Part = part;
            step = Run;
            next = Time.time + Random.value * Look;
        }

        private void Update()
        {
            if (Time.time >= next)
                Again();
            if (!near)
                return;
            failed = true;
            KwShipBody.Step("Broadside ship decoration", step!);
            enabled = !failed;
        }

        private void Again()
        {
            next = Time.time + Look;
            bool was = near;
            near = GameCamera.instance != null && (GameCamera.instance.transform.position - transform.position).sqrMagnitude < Near * Near &&
                (!Aboard || TryGetComponent(out KwShipRider rider) && rider.On != null);
            if (was && !near)
                Rest();
        }

        private void Run()
        {
            Move(Mathf.Min(Time.deltaTime, 0.05f));
            failed = false;
        }

        /// <summary>One frame's move.</summary>
        protected abstract void Move(float dt);

        /// <summary>Left as it should stand while nobody watches it.</summary>
        protected virtual void Rest()
        {
        }
    }

    /// <summary>
    /// A hanging lantern swings: a weight on a chain from its hook, pulled toward the world's down as the ship rolls and
    /// pitches under it, a little late and a little too far, dying away; at most 40 degrees either way.
    /// </summary>
    public sealed class KwDecoSwing : KwDecoMotion
    {
        // a pendulum half a metre long (9.8 / 0.45), and how fast it settles
        private const float Pull = 22f, Drag = 1.3f, Most = 40f;
        private Vector2 angle, speed;

        protected override string Node => KwDecoLampShapes.Swing;
        protected override float Near => 30f;
        protected override bool Aboard => true;

        protected override void Move(float dt)
        {
            Vector3 up = Part.parent.InverseTransformDirection(Vector3.up);
            Vector2 plumb = new Vector2(Mathf.Atan2(up.z, up.y), Mathf.Atan2(-up.x, up.y)) * Mathf.Rad2Deg;
            speed += ((plumb - angle) * Pull - speed * Drag) * dt;
            angle += speed * dt;
            angle = new Vector2(Mathf.Clamp(angle.x, -Most, Most), Mathf.Clamp(angle.y, -Most, Most));
            Part.localRotation = Quaternion.Euler(angle.x, 0f, angle.y);
        }

        protected override void Rest()
        {
            (angle, speed) = (Vector2.zero, Vector2.zero);
            Part.localRotation = Quaternion.identity;
        }
    }

    /// <summary>The binnacle's card keeps its red point to the north (the map's top), level in its bowl's plane, swinging after the ship's turns a little late.</summary>
    public sealed class KwDecoCompass : KwDecoMotion
    {
        private const float Ease = 0.35f;
        private float yaw, speed;

        protected override string Node => KwDecoShipShapes.Card;
        protected override float Near => 12f;
        protected override bool Aboard => false;

        protected override void Move(float dt)
        {
            Vector3 north = Part.parent.InverseTransformDirection(Vector3.forward);
            yaw = Mathf.SmoothDampAngle(yaw, Mathf.Atan2(north.x, north.z) * Mathf.Rad2Deg, ref speed, Ease, Mathf.Infinity, dt);
            Part.localRotation = Quaternion.Euler(0f, yaw, 0f);
        }
    }
}
