using EliteBuildingPieces.Sets.Crossings;
using Translations;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Grounds
{
    /// <summary>
    /// The well in use: the use key draws a bucket and drinks (<see cref="WellDrink"/>). The well itself keeps nothing; that the
    /// bucket goes down and comes up is told to everybody near at that moment, and shown on their own games.
    /// </summary>
    public sealed class Well : MonoBehaviour, Hoverable, Interactable
    {
        private const string Draw = "EBP_WellDraw";
        private const float Down = 1.1f, Under = 0.45f, Up = 1.7f, Dip = WellShape.WaterLevel - 0.12f;

        private ZNetView view;
        private Transform drum, line, bucket;
        private float time;

        /// <summary>What the copy of the game's stone gets.</summary>
        public static void Dress(GameObject piece)
        {
            piece.AddComponent<Well>();
            piece.AddComponent<WaterLook>();
            Piece own = piece.GetComponent<Piece>();
            (own.m_clipGround, own.m_extraPlacementDistance) = (true, 2);
        }

        private void Awake()
        {
            view = GetComponent<ZNetView>();
            (drum, line, bucket) = (transform.Find(WellShape.Drum), transform.Find(WellShape.Line), transform.Find(WellShape.Bucket));
            Show(WellShape.Rest);
            enabled = false;
            if (view != null && view.IsValid())
                view.Register(Draw, RPC_Draw);
        }

        private void RPC_Draw(long sender)
        {
            if (RopeBridge.Headless || enabled)
                return;
            (time, enabled) = (0f, true);
        }

        // Only while the bucket is on its way.
        private void Update()
        {
            time += Time.deltaTime;
            float share = time < Down ? time / Down : time < Down + Under ? 1f : 1f - (time - Down - Under) / Up;
            Show(Mathf.Lerp(WellShape.Rest, Dip, Mathf.SmoothStep(0f, 1f, share)));
            enabled = time < Down + Under + Up;
        }

        // The bucket at a height, the rope as long as that needs, the drum turned as far as it let out.
        private void Show(float height)
        {
            if (drum == null || line == null || bucket == null)
                return;
            float hangs = WellShape.Axle - height;
            Vector3 at = bucket.localPosition;
            bucket.localPosition = new Vector3(at.x, height, at.z);
            line.localScale = new Vector3(1f, hangs / WellShape.LineLong, 1f);
            drum.localRotation = Quaternion.Euler((WellShape.Rest - height) / WellShape.DrumRadius * Mathf.Rad2Deg, 0f, 0f);
        }

        public string GetHoverName() => Lang.Get("ebp_grounds_well");

        public float GetHoverOffset() => 0f;

        public string GetHoverText()
        {
            if (view == null || !view.IsValid() || Player.m_localPlayer == null)
                return "";
            string text = GetHoverName() + "\n" + LinePost.Key("$KEY_Use") + Lang.Get("ebp_grounds_well_use");
            long wait = WellDrink.Wait(Player.m_localPlayer);
            if (wait > 0)
                text += "\n" + Lang.Format("ebp_grounds_well_wait", StatusEffect.GetTimeString(wait));
            return Localization.instance.Localize(text);
        }

        public bool Interact(Humanoid user, bool hold, bool alt)
        {
            if (hold || enabled || !(user is Player player) || view == null || !view.IsValid())
                return false;
            WellDrink.Take(player);
            view.InvokeRPC(ZNetView.Everybody, Draw);
            return false;
        }

        public bool UseItem(Humanoid user, ItemDrop.ItemData item) => false;
    }
}
