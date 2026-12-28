using PatchGuard;
using UnityEngine;

namespace Broadside
{
    /// <summary>
    /// A rowing bench in the world, on every peer. E asks its owner for it (<see cref="AskCall"/>), as a cannon is taken:
    /// with no rower on it the owner writes his id to its ZDO (<see cref="RowerKey"/>) and hands him the ZDO, and he sits
    /// down the game's way (<c>Player.AttachStart</c>, as on its chairs; moving or a jump gets up). While he sits his own game spends
    /// his stamina as he rows and writes when he is spent (<see cref="TiredKey"/>). Who rows is that ZDO's word, true only
    /// while he is really there (<see cref="Rower"/>); the ship's owner counts the oars at work (<see cref="KwOarCrew"/>)
    /// and every screen draws them (<see cref="KwOarLook"/>). A placement ghost lays its oar to the ship aimed at.
    /// </summary>
    public sealed class KwOar : MonoBehaviour, Hoverable, Interactable
    {
        public const string RowerKey = "bs_oar_rower", TiredKey = "bs_oar_tired", AskCall = "BS_Oar_Ask", AnswerCall = "BS_Oar_Answer";
        private static readonly int RowerHash = RowerKey.GetStableHashCode(), TiredHash = TiredKey.GetStableHashCode();
        private const float Reach = 2.5f, Seated = 1.5f;

        private KwOarLook? look;
        private Transform seat = null!;
        private bool broken, sitting;

        public ZNetView? Net { get; private set; }

        public KwAboardShip Aboard { get; private set; } = null!;

        /// <summary>How its oar lies on its ship; null on none, or where there is no side to row over.</summary>
        public KwOarLay? Lay { get; private set; }

        /// <summary>The place its rower sits, facing aft.</summary>
        public Transform Seat => seat;

        private ZDO? Zdo => Net != null && Net.IsValid() ? Net.GetZDO() : null;

        /// <summary>Its rower, sitting there now; null with none.</summary>
        public Player? Rower
        {
            get
            {
                long id = Zdo?.GetLong(RowerHash, 0L) ?? 0L;
                Player? player = id != 0L ? Player.GetPlayer(id) : null;
                return player != null && !player.IsDead() && (player.transform.position - seat.position).sqrMagnitude < Seated * Seated ? player : null;
            }
        }

        public bool Tired => Zdo?.GetBool(TiredHash) ?? false;

        /// <summary>Whether it adds to the rowing now: laid on a ship, a rower on it, not spent.</summary>
        public bool Working => Lay.HasValue && !Tired && Rower != null;

        private void Awake()
        {
            Net = GetComponent<ZNetView>();
            seat = transform.Find(KwOars.Seat + "/" + KwOars.Attach);
            Aboard = new KwAboardShip(this);
            look = KwShipBody.Drawn ? new KwOarLook(this) : null;
            if (Zdo == null)
                return;
            Net.Register<long>(AskCall, (sender, player) => Guard.Run("Broadside oar", () => Asked(sender, player)));
            Net.Register<bool>(AnswerCall, (_, granted) => Guard.Run("Broadside oar", () => Answer(granted)));
        }

        private void OnDestroy() => KwOarCrew.Remove(Aboard.On, this);

        // A throw is reported once and stops this oar, rather than once a frame.
        private void Update()
        {
            if (broken)
                return;
            broken = true;
            Guard.Run("Broadside oar", static o => o.Tick(Time.deltaTime), this);
            broken = false;
        }

        private void LateUpdate()
        {
            if (broken || look == null || Zdo == null)
                return;
            broken = true;
            Guard.Run("Broadside rower", static o => o.look!.Hands(o, Time.deltaTime), this);
            broken = false;
        }

        private void Tick(float dt)
        {
            if (Zdo == null)
            {
                Ghost();
                return;
            }
            KwShipRiders? was = Aboard.On;
            if (Aboard.Look())
                Board(was);
            if (sitting)
                Sit(dt);
            look?.Draw(this, dt);
        }

        // Aboard another ship, or none: its oar laid to that one's side, itself counted there.
        private void Board(KwShipRiders? was)
        {
            KwOarCrew.Remove(was, this);
            KwShipRiders? ship = Aboard.On;
            Lay = ship != null && KwOarLay.Find(ship, ship.transform.InverseTransformPoint(transform.position), out KwOarLay lay) == null ? lay : (KwOarLay?)null;
            Shape();
            if (ship != null)
                KwOarCrew.Add(ship, this);
        }

        // The ghost over a launched ship: laid as it would lie there.
        private void Ghost()
        {
            KwShipRiders? ship = KwShipRiderAim.Ship;
            if (ship == null || KwOarLay.Find(ship, ship.transform.InverseTransformPoint(transform.position), out KwOarLay lay) != null)
                return;
            Lay = lay;
            Shape();
            look?.Lay(this);
        }

        // The seat at its height with its trestles, its box and its rowlock on the side, on every peer (the seat is where he sits).
        private void Shape()
        {
            if (!Lay.HasValue)
                return;
            KwOarLay lay = Lay.Value;
            transform.Find(KwOars.Seat).localPosition = new Vector3(0f, lay.Seat, 0f);
            transform.Find(KwOars.Legs).localScale = new Vector3(1f, lay.Seat, 1f);
            transform.Find(KwOars.Feet).localPosition = new Vector3(0f, Mathf.Max(0f, lay.Seat - 0.5f), -0.62f);
            seat.localPosition = new Vector3(0f, KwSeatHeight.Under, 0f);
            if (TryGetComponent(out BoxCollider box))
                (box.center, box.size) = (new Vector3(0f, lay.Seat / 2f, 0f), new Vector3(box.size.x, lay.Seat, box.size.z));
        }

        public bool Interact(Humanoid user, bool hold, bool alt)
        {
            if (hold || !(user is Player player) || player != Player.m_localPlayer || Zdo == null || Why(player) is string why && Say(player, why))
                return false;
            Net!.InvokeRPC(AskCall, player.GetPlayerID());
            return false;
        }

        // Why the player may not sit down now; empty when nothing need be said; null: he may.
        private string? Why(Player player)
        {
            if (player.IsAttached() || player.GetDoodadController() != null || (player.transform.position - transform.position).sqrMagnitude > Reach * Reach)
                return "";
            if (!Lay.HasValue)
                return "There is no side here to row over";
            return Rower != null ? "$msg_blocked" : player.IsEncumbered() ? "" : null;
        }

        private static bool Say(Player player, string words)
        {
            if (words.Length > 0)
                player.Message(MessageHud.MessageType.Center, words);
            return true;
        }

        // On the owner: the bench to the asker when nobody sits on it, its ZDO with it.
        private void Asked(long sender, long player)
        {
            if (Zdo is not ZDO zdo || !zdo.IsOwner())
                return;
            bool free = Rower == null || zdo.GetLong(RowerHash, 0L) == player;
            if (free)
            {
                zdo.Set(RowerHash, player);
                zdo.Set(TiredHash, false);
                ZDOMan.instance.ForceSendZDO(sender, zdo.m_uid);
                zdo.SetOwner(sender);
            }
            Net!.InvokeRPC(sender, AnswerCall, free);
        }

        private void Answer(bool granted)
        {
            Player? me = Player.m_localPlayer;
            if (me == null || me.IsAttached())
                return;
            if (!granted)
            {
                me.Message(MessageHud.MessageType.Center, "$msg_blocked");
                return;
            }
            me.AttachStart(seat, gameObject, false, false, true, "attach_chair", new Vector3(0f, 0.5f, 0f));
            sitting = true;
        }

        // On the rower's own game: his stamina while the crew rows, spent and rested; once he is up, the bench free.
        private void Sit(float dt)
        {
            Player? me = Player.m_localPlayer;
            ZDO zdo = Zdo!;
            if (me == null || !me.IsAttached() || me.GetAttachPoint() != seat)
            {
                sitting = false;
                if (zdo.IsOwner())
                    zdo.Set(RowerHash, 0L);
                return;
            }
            bool tired = Tired;
            if (!tired && KwOarCrew.CallOf(Aboard.On) != KwOarCall.Rest)
                me.UseStamina(KwOarPower.Stamina * dt);
            bool now = tired ? me.GetStaminaPercentage() < KwOarPower.Rested : !me.HaveStamina();
            if (now != tired && zdo.IsOwner())
                zdo.Set(TiredHash, now);
        }

        public bool UseItem(Humanoid user, ItemDrop.ItemData item) => false;

        public string GetHoverText()
        {
            Player? me = Player.m_localPlayer;
            if (Zdo == null || me == null)
                return KwOars.Label;
            string? why = Why(me);
            string line = why == null ? KwAboardWords.Use + "Take the oar" : why.Length == 0 ? "" : string.Format(KwAboardWords.Grey, Rower != null ? "Someone rows here" : why);
            return Localization.instance.Localize(line.Length > 0 ? KwOars.Label + "\n" + line : KwOars.Label);
        }

        public string GetHoverName() => KwOars.Label;

        public float GetHoverOffset() => 0f;
    }

    /// <summary>
    /// How far under a seat's top the game puts a sitting player's own place, measured once from its bench (its chair's
    /// attach point against the top of its boards), so a rower sits on his bench as players sit on the game's.
    /// </summary>
    public static class KwSeatHeight
    {
        private const float Usual = -0.35f;
        private static float? under;

        public static float Under
        {
            get
            {
                if (under.HasValue || ZNetScene.instance == null)
                    return under ?? Usual;
                GameObject? bench = ZNetScene.instance.GetPrefab("piece_bench01");
                Chair? chair = bench != null ? bench.GetComponentInChildren<Chair>(true) : null;
                float top = chair != null ? Top(bench!.transform) : float.NaN;
                float found = chair != null ? bench!.transform.InverseTransformPoint(chair.m_attachPoint.position).y - top : float.NaN;
                under = found > -0.8f && found < 0.2f ? found : Usual;
                return under.Value;
            }
        }

        // The highest point of the bench's meshes over its foot; not a number with none.
        private static float Top(Transform bench)
        {
            float top = float.NaN;
            foreach (MeshFilter part in bench.GetComponentsInChildren<MeshFilter>(true))
            {
                if (part.sharedMesh == null)
                    continue;
                Bounds box = part.sharedMesh.bounds;
                for (int i = 0; i < 8; i++)
                {
                    Vector3 corner = box.center + Vector3.Scale(box.extents, new Vector3((i & 1) * 2 - 1, (i & 2) - 1, (i >> 2) * 2 - 1));
                    float y = bench.InverseTransformPoint(part.transform.TransformPoint(corner)).y;
                    top = float.IsNaN(top) ? y : Mathf.Max(top, y);
                }
            }
            return top;
        }
    }
}
