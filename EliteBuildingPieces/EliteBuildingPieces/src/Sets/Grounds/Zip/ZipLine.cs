using System;
using System.Collections.Generic;
using EliteBuildingPieces.Kit;
using EliteBuildingPieces.Sets.Crossings;
using Translations;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Grounds
{
    /// <summary>
    /// A hung zip line, from A, the upper post, down to B. It never moves and keeps nothing but its ends. The use key at the
    /// upper post starts the ride (<see cref="ZipRide"/>) on that player's own game. Its rope can be hit and taken down near its
    /// posts; between them it has nothing to run into.
    /// </summary>
    public sealed class ZipLine : HungLine
    {
        private const float RopeThick = 0.034f, Grip = 1.8f;

        /// <summary>The level way down it, and its length along the ground.</summary>
        public Vector3 Way { get; private set; }
        public float Run { get; private set; }

        /// <summary>A point of its rope: 0 at the upper post, 1 at the lower.</summary>
        public Vector3 Rope(float along) => ZipPlan.Hang(A, B, along);

        protected override bool Leaves(Vector3 post) => Same(post, A);

        protected override void Make(ZDO zdo)
        {
            Vector3 way = new Vector3(B.x - A.x, 0f, B.z - A.z);
            (Run, Way) = (way.magnitude, way.normalized);
            transform.rotation = Quaternion.LookRotation(Way);
            Shape shape = new Shape(LinePrefabs.Zip, Kit.Frame.Identity, new System.Random(1));
            foreach (bool upper in new[] { true, false })
                Handhold(shape, upper);
            if (!RopeBridge.Headless)
                Ropes.Lay(shape, ZipPlan.Path(A, B).ConvertAll(transform.InverseTransformPoint), RopeThick, 5);
            PieceModel.Wear(gameObject, shape, LinePrefabs.Materials, Array.Empty<string>());
            GetComponent<Piece>().m_resources = LinePlan.Requirements(ZipPlan.CostOf(Vector3.Distance(A, B)));
            if (RopeBridge.Headless)
                return;
            GetComponent<WearNTear>().UpdateVisual(false);
            gameObject.AddComponent<ZipHooks>().Hang(this);
        }

        // What the hammer finds at an end of the rope.
        private void Handhold(Shape shape, bool upper)
        {
            float near = 0.4f / Run, far = (0.4f + Grip) / Run;
            Vector3 a = transform.InverseTransformPoint(Rope(upper ? near : 1f - near)), b = transform.InverseTransformPoint(Rope(upper ? far : 1f - far));
            shape.Collider(Kit.Frame.Between(a, b, new Vector3(0f, 1f, 0f)), new Vector3(0.12f, Vector3.Distance(a, b), 0.12f), true);
        }

        // The rope's mesh is this line's own; the hooks' are shared by all lines.
        protected override void OnDestroy()
        {
            base.OnDestroy();
            if (!Made)
                return;
            foreach (MeshFilter part in GetComponentsInChildren<MeshFilter>(true))
            {
                if (part.GetComponentInParent<ZipHook>(true) == null)
                    Destroy(part.sharedMesh);
            }
        }

        public override string PostText(Vector3 post) => LinePost.Key("$KEY_Use") + Lang.Get("ebp_grounds_zipline_ride");

        public override bool UseFrom(Vector3 post, Player player)
        {
            ZipRide.Begin(player, this);
            return false;
        }
    }
}
