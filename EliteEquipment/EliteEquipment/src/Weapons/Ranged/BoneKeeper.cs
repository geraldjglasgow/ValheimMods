using UnityEngine;

namespace EliteEquipment.Weapons.Ranged
{
    /// <summary>
    /// Bones turned by hand after the animator, given back before each new turn. The player's animator steps with the physics,
    /// not every frame: on a frame without a step the bones still stand as we left them, and turning them again from there
    /// would add up. <see cref="Restore"/> first (a bone nobody has moved since goes back to the animator's pose), then the
    /// turning, then <see cref="Keep"/>.
    /// </summary>
    public sealed class BoneKeeper
    {
        private readonly Transform[] bones;
        private readonly Quaternion[] posed;
        private readonly Quaternion[] left;
        private bool any;

        public BoneKeeper(params Transform[] bones)
        {
            this.bones = bones;
            posed = new Quaternion[bones.Length];
            left = new Quaternion[bones.Length];
        }

        public void Restore()
        {
            for (int i = 0; i < bones.Length; i++)
            {
                Quaternion now = bones[i].localRotation;
                if (any && now.Equals(left[i]))
                    bones[i].localRotation = posed[i];
                else
                    posed[i] = now;
            }
        }

        public void Keep()
        {
            for (int i = 0; i < bones.Length; i++)
                left[i] = bones[i].localRotation;
            any = true;
        }
    }
}
