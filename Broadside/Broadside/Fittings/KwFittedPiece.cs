using PatchGuard;
using UnityEngine;

namespace Broadside
{
    /// <summary>
    /// A deck fitting's tier on the dock (<see cref="KwFitted"/>): written into its ZDO on the placing player's game in the
    /// frame it is placed (the one picked, else that of what it stands on, <see cref="KwFittedChoice"/>), and on every peer
    /// its look put on as it appears (<see cref="KwFittedLooks"/>). A changed one is a new piece in the old one's place
    /// (<see cref="KwFittingEdit"/>), so it dresses once. One built from a blueprint has the tier it was saved with, or none.
    /// </summary>
    public sealed class KwFittedPiece : MonoBehaviour, IPlaced
    {
        private void Start() => Guard.Run("Broadside fitting material", static f => f.Dress(), this);

        public void OnPlaced() => Guard.Run("Broadside fitting material", static f => f.Adopt(), this);

        private void Dress()
        {
            if (Zdo() is ZDO zdo)
                KwFittedLooks.Dress(transform, Utils.GetPrefabName(gameObject), KwFitted.Saved(zdo));
        }

        private void Adopt() => Zdo()?.Set(KwBiomeTiers.Key, KwFittedChoice.Now.Id);

        private ZDO? Zdo()
        {
            ZNetView? view = GetComponent<ZNetView>();
            return view != null ? view.GetZDO() : null;
        }
    }
}
