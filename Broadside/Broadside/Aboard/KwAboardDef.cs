using System;
using UnityEngine;

namespace Broadside
{
    /// <summary>
    /// A set of fittings built aboard a launched ship, found by reflection (<see cref="KwAboard"/>): a class with a
    /// parameterless constructor implementing this, in a file of its own, adds its pieces to the hammer.
    /// </summary>
    public interface IKwAboardSet
    {
        /// <summary>The set's place among the others in the hammer.</summary>
        int Order { get; }

        KwAboardDef[] Pieces();
    }

    /// <summary>
    /// One fitting built aboard, as data: its prefab (<c>BS_aboard_&lt;id&gt;</c>), its words, its recipe (given back when
    /// it is removed), its health, how its model and parts are made on the bench, where it snaps on the ship aimed at and
    /// why it may not stand there.
    /// </summary>
    public sealed class KwAboardDef
    {
        public KwAboardDef(string id, string label, Action<GameObject, GameObject> build) => (Prefab, Label, Build) = (KwAboard.Prefix + id, label, build);

        public string Prefab { get; }
        public string Label { get; }
        public string Description { get; set; } = "";
        public (string Item, int Amount)[] Cost { get; set; } = new (string, int)[0];
        public float Health { get; set; } = 400f;

        /// <summary>Makes its parts on the stripped piece (first) and under its still "model" (second), on every peer.</summary>
        public Action<GameObject, GameObject> Build { get; }

        /// <summary>
        /// Where it stands on a launched ship when that point of it is aimed at (all in the ship's frame), with why it may
        /// not (null: it may); null, where it is aimed and turned as any piece.
        /// </summary>
        public Func<KwShipRiders, Vector3, KwAboardSpot>? Snap { get; set; }
    }

    /// <summary>A fitting's place on its ship, in the ship's frame, and why it may not stand there (null: it may).</summary>
    public readonly struct KwAboardSpot
    {
        public KwAboardSpot(Vector3 at, Quaternion turn, string? why = null) => (At, Turn, Why) = (at, turn, why);

        public Vector3 At { get; }
        public Quaternion Turn { get; }
        public string? Why { get; }
    }
}
