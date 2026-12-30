using System;
using EliteBuildingPieces.Kit;
using UnityEngine;

namespace EliteBuildingPieces.Sets.WoodBasics
{
    /// <summary>
    /// Poles and beams 1 m and 4 m long, in the woods that lack them, each made of what its wood's 2 m one is made of: the
    /// game's own pole and beam meshes (two end to end for 4 m, one drawn to half for 1 m), finewood's stopped beam, the
    /// dvergr's pole. On the pivots and snap points of the game's pieces of the same wood: a core wood beam is the level log,
    /// half a metre high, and a darkwood beam lies a quarter metre over its pivot.
    /// </summary>
    public static class Lengths
    {
        private const float Thick = 0.4f;

        // The wood pole's own material: named here so that a damaged 4 m one shows the worn one, as the game's does.
        private static readonly Look pole = Look.Of("wood_pole2", "woodpole2", "woodpole2_worn");

        /// <summary>An upright post so long, its middle at the origin.</summary>
        public static Action<Shape, Timber> Pole(float length) => (s, t) =>
        {
            Upright(s, t, length);
            Vector3 box = t.Tier == Tier.Timberwood ? new Vector3(0.67f, length, 0.66f) : new Vector3(Thick, length, Thick);
            s.Collider(Frame.Identity, box, true);
            s.Snap("top", 0f, length * 0.5f, 0f);
            s.Snap("bottom", 0f, length * -0.5f, 0f);
        };

        /// <summary>A level beam so long, its middle over the origin.</summary>
        public static Action<Shape, Timber> Beam(float length) => (s, t) =>
        {
            float half = length * 0.5f;
            Level(s, t, length);
            if (t.Round)
            {
                Logged(s, half);
                return;
            }
            float up = t.Tier == Tier.Darkwood ? 0.25f : 0f, thick = t.Tier == Tier.Timberwood ? 0.6f : Thick;
            s.Collider(Frame.At(0f, up, 0f), new Vector3(length, thick, thick), true);
            string place = t.Tier == Tier.Darkwood ? "end" : "edge";
            s.Snap(place, -half, up, 0f);
            s.Snap(place, half, up, 0f);
        };

        // The level log's box and snap points, at its top and bottom.
        private static void Logged(Shape s, float half)
        {
            s.Collider(Frame.Identity, new Vector3(half * 2f, 0.5f, 0.5f));
            foreach (float x in new[] { half, -half })
            {
                s.Snap("top", x, 0.25f, 0f);
                s.Snap("bottom", x, -0.25f, 0f);
            }
        }

        // ---- What each is made of ----

        private static void Upright(Shape s, Timber t, float length)
        {
            float low = length * -0.5f;
            Vector3 up = new Vector3(0f, 1f, 0f);
            if (t.Tier == Tier.CoreWood)
                s.Borrow("wood_pole_log", "New/log (1)", Turned(Vector3.zero, new Vector3(1f, 0f, 0f), new Vector3(0f, 0f, -1f)), new Vector3(1f, 1f, length * 0.5f));
            else if (t.Tier == Tier.Darkwood)
                s.Borrow("darkwood_pole", "New/default", Turned(new Vector3(0.25f, 0f, 0f), up, new Vector3(-1f, 0f, 0f)), new Vector3(length * 0.5f, 1f, 1f));
            else if (t.Tier == Tier.Timberwood)
                s.Borrow("stave_pole_2m", "New/default", Frame.At(0f, low, 0f), new Vector3(1f, length * 0.5f, 1f));
            else if (t.Tier == Tier.Wood)
                Twice(s, "wood_pole2", "New", x => Turned(new Vector3(0f, x, 0f), up, new Vector3(-1f, 0f, 0f)), new Vector3(2f, Thick, Thick), pole);
            else if (t.Tier == Tier.Ashwood)
                Twice(s, "ashwood_pole_2m", "New/default", x => Frame.At(0f, x - 0.989f, 0f), Vector3.one);
            else
                Shaped(s, t, new Vector3(0f, low, 0f), new Vector3(0f, -low, 0f));
        }

        private static void Level(Shape s, Timber t, float length)
        {
            float half = length * 0.5f;
            Vector3 along = new Vector3(0f, 1f, 0f), across = new Vector3(-1f, 0f, 0f);
            if (t.Tier == Tier.CoreWood)
                s.Borrow("wood_wall_log", "New/log", Turned(Vector3.zero, new Vector3(0f, 0f, -1f), along), new Vector3(1f, 1f, length * 0.55f));
            else if (t.Tier == Tier.Darkwood)
                s.Borrow("darkwood_beam", "New/default", Frame.Identity, new Vector3(length * 0.5f, 1f, 1f));
            else if (t.Tier == Tier.Timberwood)
                s.Borrow("stave_pole_2m", "New/default", Turned(new Vector3(half, 0f, 0f), along, across), new Vector3(1f, length * 0.5f, 1f));
            else if (t.Tier == Tier.Wood)
                Twice(s, "wood_beam", "new", x => Frame.At(x, 0f, 0f), new Vector3(2f, Thick, Thick));
            else if (t.Tier == Tier.Ashwood)
                Twice(s, "ashwood_beam_2m", "New/default", x => Turned(new Vector3(x + 1f, 0f, 0f), along, across), Vector3.one);
            else
                Shaped(s, t, new Vector3(-half, 0f, 0f), new Vector3(half, 0f, 0f));
        }

        // The game's 2 m one twice over, as two of them in a row would look; the second end is 4 m from the first.
        private static void Twice(Shape s, string prefab, string child, Func<float, Frame> at, Vector3 scale, Look look = null)
        {
            foreach (float middle in new[] { -1f, 1f })
                s.Borrow(prefab, child, at(middle), scale, look);
        }

        // Finewood and Yggdrasil wood have no game mesh of their own: the same work as their 2 m ones.
        private static void Shaped(Shape s, Timber t, Vector3 a, Vector3 b)
        {
            if (t.Tier == Tier.Yggdrasil)
                Dvergr.Pole(s, t, a, b, 0.5f);
            else
                Joints.Stopped(s, t, a, b, Thick, Thick, 0f);
        }

        // A mesh's own x and y laid these ways.
        private static Frame Turned(Vector3 at, Vector3 x, Vector3 y) => new Frame(at, x, y, Vector3.Cross(x, y));
    }
}
