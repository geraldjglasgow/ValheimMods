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
            List<IconRequest> requests = new List<IconRequest>();
            foreach ((GameObject prefab, bool behind) in prefabs)
                requests.Add(new IconRequest(prefab, behind));
            return RenderAll(requests, null, warn);
        }

        /// <summary>
        /// As above, the icons with a stamp kept in a folder and read back from it at the next launch (<see cref="IconCache"/>).
        /// </summary>
        public static int RenderAll(IEnumerable<IconRequest> requests, string? folder, Action<string> warn)
        {
            IconCache? kept = folder != null ? new IconCache(folder) : null;
            if (!CanRender)
                return 0;
            int set = 0;
            IconRig? rig = null;
            try
            {
                foreach (IconRequest request in requests)
                    set += Render(ref rig, request, kept, warn) ? 1 : 0;
            }
            finally
            {
                rig?.Dispose();
            }
            return set;
        }

        private static bool Render(ref IconRig? rig, IconRequest request, IconCache? kept, Action<string> warn)
        {
            GameObject prefab = request.Prefab;
            Piece? piece = prefab.GetComponent<Piece>();
            if (piece == null)
                return false;
            try
            {
                Sprite? icon = request.Stamp != null ? kept?.Find(prefab.name, request.Stamp) : null;
                if (icon == null)
                {
                    rig ??= new IconRig();
                    Color32[]? pixels = rig.Pixels(prefab.transform, request.Behind);
                    icon = pixels != null ? IconPicture.Make(pixels, IconRig.Size, prefab.name) : null;
                    if (pixels != null && request.Stamp != null)
                        kept?.Keep(prefab.name, request.Stamp, pixels, IconRig.Size, warn);
                }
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
