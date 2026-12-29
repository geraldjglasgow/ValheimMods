using System.Collections.Generic;
using System.Linq;
using EliteCreaturesPack.Outlaws.Data;
using UnityEngine;

namespace EliteCreaturesPack.Outlaws.Look
{
    /// <summary>
    /// The pose of the player's skeleton, which the creature still has and its animator still moves, put on the outlaw's
    /// bones: they have the same names, order and rest turns, and differ only in where the joints lie.
    /// </summary>
    internal sealed class OutlawBorrow
    {
        private readonly Transform visual;
        private readonly Transform[] bones;
        private readonly Transform?[] theirs;
        private readonly float legs;

        public OutlawBorrow(OutlawFile file, Transform visual, Transform[] bones)
        {
            (this.visual, this.bones) = (visual, bones);
            Dictionary<string, Transform> game = visual.Find("Armature").GetComponentsInChildren<Transform>(true).GroupBy(t => t.name).ToDictionary(g => g.Key, g => g.First());
            theirs = file.Bones.Select(name => game.TryGetValue(name, out Transform bone) ? bone : null).ToArray();
            // his hips' height against the player's (the player stands with them about 0.98 m up)
            legs = file.At[0].y / 0.98f;
        }

        public void Take(Quaternion[] was, Vector3 wasHips, float share)
        {
            Transform? hips = theirs[0];
            if (hips == null)
            {
                return;
            }
            bones[0].localRotation = Quaternion.Slerp(was[0], Quaternion.Inverse(visual.rotation) * hips.rotation, share);
            bones[0].localPosition = Vector3.Lerp(wasHips, visual.InverseTransformPoint(hips.position) * legs, share);
            for (int i = 1; i < bones.Length; i++)
            {
                if (theirs[i] != null)
                {
                    bones[i].localRotation = Quaternion.Slerp(was[i], theirs[i]!.localRotation, share);
                }
            }
        }
    }
}
