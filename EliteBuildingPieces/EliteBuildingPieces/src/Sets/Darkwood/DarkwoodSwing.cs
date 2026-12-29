using EliteBuildingPieces.CoreWood;
using EliteBuildingPieces.Kit;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Darkwood
{
    /// <summary>
    /// What makes the copy of a game door swing our leaves: <see cref="GateSwing"/>, and on each leaf the resting body the
    /// game's own has. By that body the game knows a moving part: nothing can be built onto a leaf, and a leaf holds
    /// nothing up.
    /// </summary>
    public static class DarkwoodSwing
    {
        public const string Left = "door_left", Right = "door_right";

        public static void Dress(GameObject door)
        {
            foreach (string name in new[] { Left, Right })
            {
                Transform leaf = door.transform.Find(name);
                if (leaf == null)
                    continue;
                Rigidbody body = leaf.gameObject.AddComponent<Rigidbody>();
                (body.isKinematic, body.useGravity) = (true, false);
            }
            door.AddComponent<GateSwing>();
        }
    }
}
