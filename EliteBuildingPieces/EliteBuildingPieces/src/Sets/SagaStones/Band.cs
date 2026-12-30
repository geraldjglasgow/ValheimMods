using System.Collections.Generic;
using EliteBuildingPieces.Kit;
using EliteBuildingPieces.Sets.CarvedWood.Carving;
using UnityEngine;

namespace EliteBuildingPieces.Sets.SagaStones
{
    /// <summary>
    /// A flat ground, the front (-z) of a frame, on which a pattern that runs along y is sawn off straight at both ends: there the
    /// next block goes on with it, so the ribbons may cross the joint at any slant.
    /// </summary>
    internal sealed class Band : Ground
    {
        private readonly Frame at;
        private readonly float length;

        /// <summary>The frame's origin is the band's middle.</summary>
        public Band(Frame at, float length)
        {
            (this.at, this.length) = (at, length);
        }

        public override IEnumerable<Edge> Edges(Vector2 min, Vector2 max)
        {
            yield return new Edge(new Vector2(0f, 1f), length * 0.5f, true);
            yield return new Edge(new Vector2(0f, -1f), length * 0.5f, true);
        }

        public override Vector3 Point(Vector3 p, int flat) => at.Point(new Vector3(p.x, p.y, -p.z));

        public override Vector3 Way(Vector3 p, Vector3 way, int flat) => at.Way(new Vector3(way.x, way.y, -way.z));
    }
}