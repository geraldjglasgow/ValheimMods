using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace PieceIcons
{
    /// <summary>
    /// Build menu icons rendered from the pieces themselves, for pieces made at runtime with no picture of their own: each
    /// piece's drawn parts in their own materials, under the same light at any hour (<see cref="IconRig"/>). Clients
    /// only: a dedicated server has no graphics device and renders nothing. A piece whose icon fails keeps the one it
    /// has, and a failure never stops the pieces being made.
    /// </summary>
    public static class IconRenderer
    {
        public static bool CanRender => SystemInfo.graphicsDeviceType != GraphicsDeviceType.Null;

        /// <summary>
        /// Sets the icon of every prefab that has a Piece and draws something, seen from its front (-z) or from behind (a
        /// roof, a stair); returns how many were set. What could not be rendered is told to warn.
        /// </summary>
        public static int RenderAll(IEnumerable<(GameObject Prefab, bool Behind)> prefabs, Action<string> warn)
        {
            if (!CanRender)
                return 0;
            int set = 0;
            IconRig? rig = null;
            try
            {
                foreach ((GameObject prefab, bool behind) in prefabs)
                    set += Render(ref rig, prefab, behind, warn) ? 1 : 0;
            }
            finally
            {
                rig?.Dispose();
            }
            return set;
        }

        private static bool Render(ref IconRig? rig, GameObject prefab, bool behind, Action<string> warn)
        {
            Piece? piece = prefab.GetComponent<Piece>();
            if (piece == null)
                return false;
            try
            {
                rig ??= new IconRig();
                Sprite? icon = rig.Shoot(prefab.transform, prefab.name, behind);
                if (icon != null)
                    piece.m_icon = icon;
                else
                    warn($"nothing of {prefab.name} draws; it keeps its icon");
                return icon != null;
            }
            catch (Exception e)
            {
                warn($"the icon of {prefab.name} could not be rendered ({e.Message}); it keeps its icon");
                return false;
            }
        }
    }
}
