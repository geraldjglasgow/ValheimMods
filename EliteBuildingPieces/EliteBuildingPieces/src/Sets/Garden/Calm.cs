using System.Collections.Generic;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Garden
{
    /// <summary>
    /// Holds a hedge's leaves on the hedge. The game's bush sways far in the wind and leans out of the way of whoever walks into
    /// it, which would bare the inside of a hedge no one can walk through: the hedges wear a copy of its material that moves
    /// as little as the game's vines do on a wall. One copy each of the green and of the yellow one, shared by every hedge.
    /// </summary>
    internal static class Calm
    {
        private static readonly (int Id, float Value)[] still =
        {
            (Shader.PropertyToID("_PushDistance"), 0f), (Shader.PropertyToID("_SwayDistance"), 0.3f), (Shader.PropertyToID("_RippleDistance"), 0.3f),
            (Shader.PropertyToID("_RippleSpeed"), 100f),
        };

        private static readonly Dictionary<Material, Material> made = new Dictionary<Material, Material>();

        /// <summary>Gives the piece's leaves the calm copies. The game's own material stays as it is.</summary>
        public static void Leaves(GameObject piece)
        {
            foreach (MeshRenderer renderer in piece.GetComponentsInChildren<MeshRenderer>(true))
            {
                Material own = renderer.sharedMaterial;
                if (own != null && (own.name == Sprig.Bush.Material || own.name == Sprig.Bush.Worn))
                    renderer.sharedMaterial = Of(own);
            }
        }

        private static Material Of(Material own)
        {
            if (made.TryGetValue(own, out Material calm) && calm != null)
                return calm;
            calm = new Material(own) { name = "ebp_" + own.name };
            foreach ((int id, float value) in still)
            {
                if (calm.HasProperty(id))
                    calm.SetFloat(id, value);
            }
            return made[own] = calm;
        }
    }
}
