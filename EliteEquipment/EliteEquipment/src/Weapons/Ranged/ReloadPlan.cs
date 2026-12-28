using System;
using UnityEngine;

namespace EliteEquipment.Weapons.Ranged
{
    /// <summary>What the right hand holds or heads for in a reload.</summary>
    public enum Spot
    {
        Grip,
        String,
        Handle,
        Hip,
        Above,
        Lay,
        Press,
    }

    /// <summary>From this moment the right hand is at this spot; <see cref="Bow"/> is how its way there arches (player's right, up, ahead).</summary>
    public readonly struct HandKey
    {
        public readonly float At;
        public readonly Spot Spot;
        public readonly Vector3 Bow;

        public HandKey(float at, Spot spot, float right = 0f, float up = 0f, float ahead = 0f)
        {
            At = at;
            Spot = spot;
            Bow = new Vector3(right, up, ahead);
        }
    }

    /// <summary>
    /// One way of reloading, on its clip's own seconds: the clip, where the right hand is, how far the string is drawn, how
    /// far the lever or crank is turned, where the claw is, when a bolt is taken from the belt and when it lies in the groove.
    /// The three are the workshop's <c>assets/ee_ranged/reloads.py</c>, number for number (<see cref="ReloadPlans"/>).
    /// </summary>
    public sealed class ReloadPlan
    {
        public string Clip;
        public float Seconds;
        public HandKey[] Hand;
        public Func<CrossbowShape, float, float> Drawn;
        public Func<float, float> Turned = time => 0f;
        public Func<CrossbowShape, float, float> Claw = (shape, time) => 1f;
        public float Taken;
        public float Laid;

        /// <summary>The moment the string snaps into the nut.</summary>
        public float Spanned;

        /// <summary>The sounds, each at its moment.</summary>
        public (float At, ReloadSound Sound)[] Sounds;

        /// <summary>The key the hand comes from now; it goes to the one after it.</summary>
        public int KeyAt(float time)
        {
            int i = 0;
            while (i + 1 < Hand.Length && Hand[i + 1].At <= time)
                i++;
            return i;
        }

        /// <summary>A place on the crossbow, in its own frame, at this moment (the hip is the player's, not the crossbow's).</summary>
        public Vector3 Place(Spot spot, CrossbowShape shape, float time)
        {
            Vector3 lay = shape.Nut + new Vector3(0f, 0.050f, 0.200f);
            switch (spot)
            {
                case Spot.String: return shape.String(Drawn(shape, time)) + new Vector3(0.004f, 0.010f, -0.014f);
                case Spot.Handle: return shape.Handle(Turned(time));
                case Spot.Lay: return lay;
                case Spot.Press: return lay + new Vector3(0f, -0.018f, -0.020f);
                case Spot.Above: return lay + new Vector3(0.050f, 0.085f, -0.030f);
                default: return OnGrip(shape);
            }
        }

        public static Vector3 OnGrip(CrossbowShape shape) => shape.Grip + new Vector3(0.012f, 0.012f, 0f);
    }
}
