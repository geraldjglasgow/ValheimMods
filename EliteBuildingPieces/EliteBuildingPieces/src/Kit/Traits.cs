using UnityEngine;

namespace EliteBuildingPieces.Kit
{
    /// <summary>
    /// What a material does whatever the piece: how each kind of damage hurts it, whether rain wears it, fire takes it, ash or
    /// heavy snow break it, and how it sounds placed, hit and broken. Taken from the game's own piece of that material, so
    /// an ashwood door that opens like the plain wood one still weathers the Ashlands as ashwood does.
    /// </summary>
    public static class Traits
    {
        public static void Give(GameObject piece, ScenePrefabs scene, string from)
        {
            GameObject source = scene.Find(from);
            if (source == null || !source.TryGetComponent(out WearNTear theirs) || !piece.TryGetComponent(out WearNTear ours))
            {
                Plugin.Log.LogWarning($"EliteBuildingPieces: the game's {from} was not found: {piece.name} keeps the damage rules of the piece it copies");
                return;
            }
            (ours.m_damages, ours.m_minToolTier) = (theirs.m_damages, theirs.m_minToolTier);
            // What the game lets stand in the rain (a gate, a gable under its roof) does so in every material.
            ours.m_noRoofWear &= theirs.m_noRoofWear;
            (ours.m_burnable, ours.m_snowDamageImmune) = (theirs.m_burnable, theirs.m_snowDamageImmune);
            (ours.m_ashDamageImmune, ours.m_ashDamageResist) = (theirs.m_ashDamageImmune, theirs.m_ashDamageResist);
            (ours.m_hitEffect, ours.m_destroyedEffect, ours.m_switchEffect) = (theirs.m_hitEffect, theirs.m_destroyedEffect, theirs.m_switchEffect);
            if (source.TryGetComponent(out Piece placed) && piece.TryGetComponent(out Piece own))
                own.m_placeEffect = placed.m_placeEffect;
        }
    }
}