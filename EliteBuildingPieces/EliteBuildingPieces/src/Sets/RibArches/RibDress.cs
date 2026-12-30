using System;
using UnityEngine;

namespace EliteBuildingPieces.Sets.RibArches
{
    /// <summary>
    /// Where each rib piece weighs. The arch, the post and the jaw are weighed over their own foot, and only that measure
    /// counts, so they fall when their foot is taken; the spine weighs where its bone lies under the ridge.
    /// </summary>
    public static class RibDress
    {
        // How high over the foot a piece is weighed; how far its leg feels for the ground under it, and up to where.
        private const float Up = 0.6f, Below = 0.15f, High = 1.6f;

        /// <summary>Half an arch, held by its leg.</summary>
        public static Action<GameObject> Arch(RibLine line) => piece => Stand(piece, line.Foot);

        /// <summary>A post, held from below only.</summary>
        public static void Post(GameObject piece) => Stand(piece, new Vector2(0f, -RibPost.Half));

        // Weighed over the foot and held by the leg, from the point of the wall line it stands at.
        private static void Stand(GameObject piece, Vector2 foot)
        {
            float x = foot.x + RibLine.In + RibBone.Thick * 0.5f;
            Weigh(piece, new Vector3(x, foot.y + Up, 0f));
            RibLeg leg = piece.AddComponent<RibLeg>();
            leg.Middle = new Vector3(x + 0.02f, foot.y + (High - Below) * 0.5f, 0f);
            leg.Size = new Vector3(RibBone.Thick - 0.04f, High + Below, RibBone.Deep * 2f);
        }

        /// <summary>The jaw gateway weighed over its own foot.</summary>
        public static Action<GameObject> Jaw => piece => Weigh(piece, new Vector3(0f, JawGate.FootY + Up, 0f));

        /// <summary>The spine weighed under the ridge, where its bone lies.</summary>
        public static Action<GameObject> Spine => piece =>
            piece.GetComponent<WearNTear>().m_comOffset = new Vector3(0f, -RibSpine.Under, 0f);

        private static void Weigh(GameObject piece, Vector3 at)
        {
            WearNTear wear = piece.GetComponent<WearNTear>();
            wear.m_comOffset = at;
            wear.m_forceCorrectCOMCalculation = true;
        }
    }
}
