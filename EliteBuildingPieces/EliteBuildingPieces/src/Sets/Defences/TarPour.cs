using UnityEngine;

namespace EliteBuildingPieces.Sets.Defences
{
    /// <summary>
    /// One pour of the cauldron as every peer sees it, from the moment it was tipped: the kettle goes over, the tar falls to
    /// whatever is straight below the lip, bursts into flames there, and the kettle swings back while it burns. On the game of
    /// the player who tipped it the fire also strikes once a second (<see cref="TarHarm"/>). A dedicated server only turns the
    /// kettle, whose collider others walk into. Switched off between pours.
    /// </summary>
    public sealed class TarPour : MonoBehaviour
    {
        /// <summary>How long a pour takes until the next may begin, its fire included.</summary>
        public const float Whole = 10.5f;

        private const float Tilt = 100f, Tipped = 0.8f, Flows = 0.55f, Dry = 2.7f, Back = 2.9f, Upright = 4.2f, Gravity = 9.8f;
        private const float Deepest = 40f, Splash = 40f, Burn = 14f;
        private const int Strikes = 7;

        private Transform kettle, tar, stream;
        private TarFire fire;
        private Vector3 landing;
        private float at, fall, lands;
        private int struck, splashed;
        private bool harms;

        private void Awake()
        {
            enabled = false;
            kettle = transform.Find(CauldronShape.Kettle);
            tar = kettle.Find(CauldronShape.Tar);
            stream = transform.Find(CauldronShape.Stream);
        }

        /// <summary>Shows how much tar is in it, 0 to 1.</summary>
        public void Fill(float share)
        {
            tar.gameObject.SetActive(share > 0f);
            float wide = Mathf.Lerp(1.08f, 0.96f, share);
            tar.localPosition = new Vector3(0f, Mathf.Lerp(CauldronShape.TarLow, CauldronShape.TarHigh, share), 0f);
            tar.localScale = new Vector3(wide, 1f, wide);
        }

        /// <summary>Begins a pour that was tipped so many seconds ago; harms: this game strikes those below.</summary>
        public void Begin(float since, bool harms)
        {
            Clear();
            // Measured while the kettle is upright: tipped, it would be in the way.
            Vector3 lip = transform.TransformPoint(CauldronShape.Lip);
            fall = Physics.Raycast(lip, Vector3.down, out RaycastHit hit, Deepest, TarHarm.Solid, QueryTriggerInteraction.Ignore) ? hit.distance : Deepest;
            // On water it floats and burns on.
            if (lip.y > ZoneSystem.c_WaterLevel)
                fall = Mathf.Min(fall, lip.y - ZoneSystem.c_WaterLevel);
            landing = lip + Vector3.down * fall;
            lands = Flows + Mathf.Sqrt(2f * fall / Gravity);
            (at, this.harms) = (since, harms);
            // What has already happened is not caught up on: a player walking in sees the fire and hears no splash.
            struck = Mathf.Max(0, Mathf.CeilToInt(since - lands));
            splashed = since > lands + 1f ? 2 : 0;
            enabled = true;
        }

        private void Update()
        {
            at += Time.deltaTime;
            Show(at);
            if (splashed < 2 && at >= lands + splashed * 0.9f)
            {
                splashed++;
                TarFire.Burst(landing);
            }
            Burns(at >= lands + 0.25f && at < lands + Strikes - 0.5f);
            if (struck < Strikes && at >= lands + struck)
                Strike();
            if (at >= Whole)
                Clear();
        }

        // Lights the fire on the ground, or lets it go out.
        private void Burns(bool burns)
        {
            if (burns && fire == null)
                fire = TarFire.Light(landing);
            if (burns || fire == null)
                return;
            fire.Die();
            fire = null;
        }

        private void Strike()
        {
            if (harms)
                TarHarm.Strike(Player.m_localPlayer, landing, struck == 0 ? Splash : Burn);
            struck++;
        }

        // The kettle's tilt and the stream's two ends at this moment.
        private void Show(float time)
        {
            float over = time < Back ? Mathf.SmoothStep(0f, 1f, time / Tipped) : Mathf.SmoothStep(1f, 0f, (time - Back) / (Upright - Back));
            kettle.localRotation = Quaternion.Euler(Tilt * over, 0f, 0f);
            float head = Fallen(time - Flows), tail = Fallen(time - Dry);
            bool flows = head > tail + 0.05f && !ZNet.instance.IsDedicated();
            if (stream.gameObject.activeSelf != flows)
                stream.gameObject.SetActive(flows);
            if (!flows)
                return;
            stream.localPosition = CauldronShape.Lip + Vector3.down * tail;
            stream.localScale = new Vector3(1f, (head - tail) / CauldronShape.Poured, 1f);
        }

        // How far what left the lip so long ago has fallen.
        private float Fallen(float seconds) => seconds <= 0f ? 0f : Mathf.Min(fall, 0.5f * Gravity * seconds * seconds);

        private void Clear()
        {
            enabled = false;
            Show(0f);
            Burns(false);
        }

        private void OnDestroy() => Burns(false);
    }
}
