using UnityEngine;

namespace Broadside
{
    /// <summary>
    /// A generated hull part dressed by its saved tier as it builds (<see cref="KwGenerated"/>), on every peer: its model
    /// wears the tier's look (<see cref="KwBiomeLooks"/>); a railing, a ladder, a mast or a bowsprit its tier's timber
    /// (<see cref="KwTimber"/>).
    /// </summary>
    public static class KwBiomeDress
    {
        public static void Apply(GameObject part, ZDO zdo, string tool)
        {
            KwPart? kind = KwBiomeTiers.PartOf(tool);
            if (kind != null)
                Wear(part.transform, KwBiomeLooks.For(kind.Value, KwBiomeTiers.Of(zdo)));
            else if (KwTimber.Wears(tool))
                Wear(part.transform, KwTimber.For(KwBiomeTiers.Of(zdo)));
        }

        /// <summary>A kit piece's model wearing a look (nothing changes without one).</summary>
        public static void Wear(Transform piece, Material? look)
        {
            MeshRenderer? renderer = piece.Find("model")?.GetComponent<MeshRenderer>();
            if (renderer != null && look != null && renderer.sharedMaterial != look)
                renderer.sharedMaterial = look;
        }
    }
}
