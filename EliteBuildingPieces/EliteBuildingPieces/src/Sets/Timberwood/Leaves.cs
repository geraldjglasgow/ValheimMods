using EliteBuildingPieces.CoreWood;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Timberwood
{
    /// <summary>
    /// Makes the door's and the shutters' leaves follow the game's Door (<see cref="GateSwing"/>), and gives both pieces
    /// what the game's Timberwood has and its wood door and shutter have not: heavy snow does not break them.
    /// </summary>
    public static class Leaves
    {
        /// <summary>On the prefab, once, on every peer.</summary>
        public static void Hang(GameObject piece)
        {
            piece.AddComponent<GateSwing>();
            piece.GetComponent<WearNTear>().m_snowDamageImmune = true;
        }
    }
}
