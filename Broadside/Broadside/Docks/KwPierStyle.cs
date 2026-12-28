using UnityEngine;

namespace Broadside
{
    /// <summary>
    /// How a later dock material is put together (<see cref="KwPierKind.Style"/>, DOCKS.md "The later woods"): its whole section
    /// (<see cref="Dock"/>), one upright, a piling or a dock lantern's post (<see cref="Post"/>), the band that holds a lantern's
    /// post to its dock (<see cref="Band"/>), and what its ladders are made of (<see cref="Ladder"/>). Each draws with what it is
    /// given and keeps nothing, so one serves every dock of its material.
    /// </summary>
    public abstract class KwPierStyle
    {
        public abstract KwPierRungs Ladder { get; }

        public abstract void Dock(KwPierDraft draft);

        /// <summary>An upright from its top down to its foot, half this wide, with the bands it wears near its top.</summary>
        public abstract void Post(KwPierPen pen, System.Random random, Vector3 top, Vector3 foot, float half);

        /// <summary>A band round an upright at a point on its axis.</summary>
        public abstract void Band(KwPierPen pen, Vector3 at, float half);
    }

    /// <summary>What a later material's dock ladder is made of (<see cref="KwPierLadderLater"/>): its rails, its rungs, how thick they are. Plain data.</summary>
    public readonly struct KwPierRungs
    {
        public KwPierRungs(string rail, float thick, string rung, float round)
        {
            (Rail, Thick, Rung, Round) = (rail, thick, rung, round);
        }

        /// <summary>"log" (a crooked round one), "square", or "vine" (two twisted together).</summary>
        public string Rail { get; }

        /// <summary>Half a rail's thickness.</summary>
        public float Thick { get; }

        /// <summary>"stick" (its ends past the rails), "bar" (metal), or "tread" (a flat step).</summary>
        public string Rung { get; }

        /// <summary>Half a rung's thickness.</summary>
        public float Round { get; }
    }
}
