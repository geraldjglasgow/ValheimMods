using System;
using System.Collections.Generic;
using System.Linq;
using EliteCreaturesPack.Core;
using EliteCreaturesPack.Outlaws.Data;
using UnityEngine;

namespace EliteCreaturesPack.Outlaws.Fight
{
    /// <summary>
    /// The clock of an outlaw's attacks. The game times an attack by the clip its animator plays; the outlaws' clips are
    /// their own and played on their own bones, so this keeps the time instead: which attack, since when, when it lands
    /// (<see cref="Humanoid.OnAttackTrigger"/>, on the owner) and when it is over (<see cref="Attacking"/>, which the
    /// game reads as InAttack). The owner writes the attack and its start, by the world's clock, into the ZDO; every other
    /// peer reads them there, so all see the same moment of the same blow.
    /// </summary>
    public sealed class OutlawBody : MonoBehaviour
    {
        private static readonly int Act = "ecp_outlaw_act".GetStableHashCode(), ActAt = "ecp_outlaw_at".GetStableHashCode();
        private static readonly Dictionary<Character, OutlawBody> live = new Dictionary<Character, OutlawBody>();

        /// <summary>Set on the prefab: whose numbers and clips these are.</summary>
        public string Who = "";

        private Humanoid human = null!;
        private ZNetView nview = null!;
        private float began, length;
        private long told;
        private bool landed;

        public OutlawKind Kind { get; private set; } = null!;
        public OutlawFile File { get; private set; } = null!;
        public Humanoid Human => human;

        /// <summary>The attack going on, or the last one.</summary>
        public OutlawStrike? Strike { get; private set; }

        /// <summary>Seconds since it began.</summary>
        public float Since => Time.time - began;
        public bool Attacking => Strike != null && Since < length;

        /// <summary>The character's clock if it is an outlaw, otherwise null. Asked for every humanoid many times a frame.</summary>
        public static OutlawBody? Find(Character character) => live.Count != 0 && live.TryGetValue(character, out OutlawBody body) ? body : null;

        /// <summary>The outlaws loaded on this peer.</summary>
        public static IEnumerable<OutlawBody> Loaded => live.Values;

        private void Awake()
        {
            (human, nview) = (GetComponent<Humanoid>(), GetComponent<ZNetView>());
            (Kind, File) = (OutlawKind.Of(Who), OutlawFile.Of(Who));
            live[human] = this;
        }

        private void OnDestroy() => live.Remove(human);

        /// <summary>On the owner, as the game starts an attack: the weapon in hand says which.</summary>
        public void Begin()
        {
            string? item = human.GetCurrentWeapon()?.m_dropPrefab?.name;
            int index = Array.FindIndex(Kind.Strikes, s => Kind.Item(s) == item);
            if (index < 0)
            {
                Log.Warn($"{Kind.Prefab} attacks with {item}, which is none of its attacks.");
                return;
            }
            Take(index, Time.time);
            Tell(index, ZNet.instance.GetTime().Ticks);
        }

        private void Take(int index, float at)
        {
            (Strike, began, landed) = (Kind.Strikes[index], at, false);
            length = Strike.Length(File.Moves[Strike.Clip]);
        }

        private void Tell(int index, long at)
        {
            told = at;
            nview.GetZDO().Set(Act, index);
            nview.GetZDO().Set(ActAt, at);
        }

        private void FixedUpdate()
        {
            if (!nview.IsValid())
            {
                return;
            }
            if (nview.IsOwner())
            {
                SafeCall.Run("outlaw attack", static body => body.Fight(), this);
            }
            else
            {
                SafeCall.Run("outlaw attack heard", static body => body.Listen(), this);
            }
        }

        private void Fight()
        {
            if (!Attacking)
            {
                return;
            }
            if (human.IsStaggering() || human.IsDead())
            {
                Strike = null;
                Tell(0, 0L);
                return;
            }
            if (Strike!.Hop > 0f)
            {
                Spring(Strike);
            }
            if (!landed && Since >= Strike.Warn)
            {
                landed = true;
                human.OnAttackTrigger();
                OutlawCalls.Sounded(this, Strike);
            }
        }

        /// <summary>Back out of reach, through the game's root motion: it takes metres a tick and moves 55 times that a second.</summary>
        private void Spring(OutlawStrike strike)
        {
            float at = strike.ClipTime(Since);
            if (at > OutlawStrike.HopFrom && at < OutlawStrike.HopTo)
            {
                human.AddRootMotion(-transform.forward * strike.Hop / (OutlawStrike.HopTo - OutlawStrike.HopFrom) / 55f);
            }
        }

        private void Listen()
        {
            long at = nview.GetZDO().GetLong(ActAt);
            if (at == told)
            {
                return;
            }
            told = at;
            int index = nview.GetZDO().GetInt(Act);
            if (at == 0L || index < 0 || index >= Kind.Strikes.Length)
            {
                Strike = null;
                return;
            }
            Take(index, Time.time - (float)(ZNet.instance.GetTime() - new DateTime(at)).TotalSeconds);
        }
    }
}
