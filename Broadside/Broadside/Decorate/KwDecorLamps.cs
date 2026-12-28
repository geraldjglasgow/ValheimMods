using System.Collections.Generic;
using UnityEngine;

namespace Broadside
{
    /// <summary>
    /// A light for every few scenes on the land (DECORATE.md, "Lights"): a lantern pole at a corner of the first scene's
    /// working space and of every third after it, its lamp hung in toward where people work, at least 9 m from any other
    /// lantern or beacon, planned or standing. It goes with its scene. A scene a step.
    /// </summary>
    public sealed class KwDecorLamps : IKwDecorTask
    {
        private const int Every = 3;
        private const float Apart = 9f, Aside = 0.7f;
        private static readonly string[] Lights = { "lanternpole", "beacon" };
        private readonly KwDecorLayout layout;
        private int next, since = Every;

        public KwDecorLamps(KwDecorLayout layout)
        {
            this.layout = layout;
        }

        public bool Step()
        {
            if (next >= layout.Scenes.Count)
                return true;
            KwPlacedScene scene = layout.Scenes[next++];
            since++;
            if (since >= Every && scene.Boxes.Count > 1 && Lit(scene))
                since = 0;
            return next >= layout.Scenes.Count;
        }

        // At a corner of its first working space, the front ones first.
        private bool Lit(KwPlacedScene scene)
        {
            KwDecorKind? kind = KwDecorKind.Find(Lights[0]);
            KwDecorBox work = scene.Boxes[1];
            float x = work.HalfX + Aside;
            foreach ((float side, float along) in new[] { (x, work.HalfZ), (-x, work.HalfZ), (x, 0f), (-x, 0f), (x, -work.HalfZ), (-x, -work.HalfZ) })
            {
                Vector3 at = work.Centre + work.Right * side + work.Forward * along;
                if (kind != null && !Near(at) && Add(scene, kind, at, work.Centre - at))
                    return true;
            }
            return false;
        }

        private bool Add(KwPlacedScene scene, KwDecorKind kind, Vector3 at, Vector3 toward)
        {
            toward.y = 0f;
            Vector3 way = toward.normalized;
            int level = Mathf.Clamp(Mathf.Max(2, scene.Shape.Scene.Level) - layout.Shift, 1, KwDecorLayout.Densities);
            // the lamp hangs to the model's -X
            float yaw = KwDecorPose.Facing(new Vector3(way.z, 0f, -way.x));
            KwDecorPlan? plan = KwDecorStand.At(layout, kind, KwDecorPlace.Ground, at, yaw, level, scene.Group);
            if (plan == null || layout.Plans.Exists(p => p.Box.Overlaps(plan.Box, 0.3f)))
                return false;
            foreach (KwPlacedScene other in layout.Scenes)
            {
                for (int b = other == scene ? 1 : 0; b < other.Boxes.Count; b++)
                {
                    if (other.Boxes[b].Overlaps(plan.Box, 0f))
                        return false;
                }
            }
            return layout.TryAdd(plan);
        }

        private bool Near(Vector3 at)
        {
            foreach (Vector3 light in layout.Area.Lights)
            {
                if (KwDecorLikes.Flat(light - at) < Apart)
                    return true;
            }
            return layout.Plans.Exists(p => System.Array.IndexOf(Lights, p.Kind.Def.Id) >= 0 && KwDecorLikes.Flat(p.Position - at) < Apart);
        }
    }
}
