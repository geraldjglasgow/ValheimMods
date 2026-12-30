using System;
using UnityEngine;

namespace EliteBuildingPieces.Sets.RibArches
{
    /// <summary>
    /// Where each rib piece weighs. The arch and the jaw are weighed over their own foot, and only their own measure
    /// counts, so they fall when their foot is taken; the spine weighs where its bone lies under the ridge.
    /// </summary>
    public static class RibDress
    {
        /// <summary>Half an arch weighed over its own foot.</summary>
        public static Action<GameObject> Arch(RibCurve c) => piece =>
        {
            WearNTear wear = piece.GetComponent<WearNTear>();
            wear.m_comOffset = new Vector3(c.FootX, c.FootY + 0.6f, 0f);
            wear.m_forceCorrectCOMCalculation = true;
        };

        /// <summary>The jaw gateway weighed over its own foot.</summary>
        public static Action<GameObject> Jaw => piece =>
        {
            WearNTear wear = piece.GetComponent<WearNTear>();
            wear.m_comOffset = new Vector3(0f, JawGate.FootY + 0.6f, 0f);
            wear.m_forceCorrectCOMCalculation = true;
        };

        /// <summary>The spine weighed under the ridge, where its bone lies.</summary>
        public static Action<GameObject> Spine => piece =>
            piece.GetComponent<WearNTear>().m_comOffset = new Vector3(0f, -RibSpine.Under, 0f);
    }
}