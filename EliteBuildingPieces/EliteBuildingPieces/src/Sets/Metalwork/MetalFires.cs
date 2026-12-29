using System;
using EliteBuildingPieces.Sets.Furnishing;
using UnityEngine;
using Object = UnityEngine.Object;

namespace EliteBuildingPieces.Sets.Metalwork
{
    /// <summary>
    /// What the copies of the game's braziers and torches keep of them and how it is fitted to our shapes: the flames, coals,
    /// light, smoke, warmth and burning touch are the game's own children, its Fireplace goes on doing the work, and
    /// <see cref="Fuels"/> gives it more than one fuel. Once, on the prefab, on every peer.
    /// </summary>
    public static class MetalFires
    {
        private const string Always = "_enabled", High = "_enabled_high", Low = "_enabled_low", Ash = "ashlayer", Base = "PlayerBase";
        private const string Warmth = "FireWarmth", Flames = "fx_Torch_Basic", Lamp = "Point light";
        private const float LanternFlame = 0.5f, LanternReach = 10f;

        public static readonly string[] BrazierParts = { Always, High, Low, Ash, Base, "Pathfinding_blocker" };
        public static readonly string[] TorchParts = { Always, Base };

        public static void Brazier(GameObject piece) => Light(piece, Fuels.Coal);

        public static void Torch(GameObject piece) => Light(piece, Fuels.Resin);

        /// <summary>The hanging brazier's fire made smaller, on a piece that goes on a wall.</summary>
        public static void WallBrazier(GameObject piece)
        {
            Light(piece, Fuels.Coal);
            foreach (string name in new[] { Always, High, Low, Ash })
                Shrink(piece.transform.Find(name));
            Fireplace fire = piece.GetComponent<Fireplace>();
            fire.m_igniteCapsuleRadius *= BrazierShapes.WallSize;
            fire.m_igniteCapsuleStart *= BrazierShapes.WallSize;
            fire.m_igniteCapsuleEnd *= BrazierShapes.WallSize;
            Piece own = piece.GetComponent<Piece>();
            (own.m_inCeilingOnly, own.m_notOnFloor, own.m_noClipping) = (false, true, false);
        }

        /// <summary>
        /// A torch's fire shut in a lantern: a small flame at this place, seen but not felt. It neither warms, frightens
        /// nor sets anything alight, and needs no open sky.
        /// </summary>
        public static Action<GameObject> Lantern(Vector3 flame) => piece =>
        {
            Light(piece, Fuels.Resin);
            Fireplace fire = piece.GetComponent<Fireplace>();
            fire.m_disableCoverCheck = true;
            (fire.m_igniteInterval, fire.m_igniteChance) = (0f, 0f);
            Transform burning = piece.transform.Find(Always);
            burning.localPosition = flame;
            for (int i = burning.childCount - 1; i >= 0; i--)
                Shut(burning.GetChild(i));
            piece.GetComponent<Piece>().m_comfortObject = burning.gameObject;
        };

        /// <summary>The iron chandelier's candles, in any metal.</summary>
        public static void Chandelier(GameObject piece)
        {
            ChandelierLight.Warm(piece, ChandelierShapes.IronFlames());
            Fuels.Fit(piece, Fuels.Resin);
        }

        private static void Light(GameObject piece, string fuel)
        {
            piece.GetComponent<Fireplace>().m_name = piece.GetComponent<Piece>().m_name;
            Fuels.Fit(piece, fuel);
        }

        private static void Shrink(Transform part)
        {
            if (part == null)
                return;
            part.localPosition *= BrazierShapes.WallSize;
            part.localScale *= BrazierShapes.WallSize;
            foreach (ParticleSystem particles in part.GetComponentsInChildren<ParticleSystem>(true))
            {
                ParticleSystem.MainModule main = particles.main;
                main.scalingMode = ParticleSystemScalingMode.Hierarchy;
            }
            // The game reads this radius as metres, for creatures that fear fire.
            Transform warmth = part.Find(Warmth);
            if (warmth != null)
                warmth.localScale /= BrazierShapes.WallSize;
        }

        private static void Shut(Transform part)
        {
            if (part.name != Flames && part.name != Lamp)
            {
                Object.DestroyImmediate(part.gameObject);
                return;
            }
            part.localPosition = Vector3.zero;
            if (part.name == Flames)
                part.localScale *= LanternFlame;
            else if (part.TryGetComponent(out Light light))
                light.range = LanternReach;
        }
    }
}