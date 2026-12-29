using UnityEngine;

namespace EliteCreaturesPack.Outlaws.Data
{
    /// <summary>
    /// One clip of an outlaw as the workshop baked it on his own body: for every thirtieth of a second the turn of each
    /// bone against its parent, where the hips are, and how far the bow is drawn.
    /// </summary>
    public sealed class OutlawMove
    {
        public const float Rate = 30f;

        public string Name = "";
        public bool Loop;
        public int Frames;

        /// <summary>The moment the clip was made to strike (or sound, or bellow), in its own seconds; -1 for none.</summary>
        public float Hit;

        /// <summary>Metres a second the feet travel at size 1; 0 for a move on the spot.</summary>
        public float Speed;

        public Vector3[] Hips = null!;
        public float[] Draw = null!;
        public Quaternion[][] Turns = null!;

        public float Length => (Frames - 1) / Rate;

        /// <summary>The two frames round a time and how far it is between them; a loop goes round, anything else holds its end.</summary>
        public void At(float time, out int from, out int to, out float part)
        {
            float frame = (Loop ? Mathf.Repeat(time, Length) : Mathf.Clamp(time, 0f, Length)) * Rate;
            from = Mathf.Min((int)frame, Frames - 1);
            to = Mathf.Min(from + 1, Frames - 1);
            part = frame - from;
        }
    }
}
