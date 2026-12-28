using UnityEngine;

namespace EliteEquipment.Weapons.Ranged
{
    /// <summary>
    /// A number over time, smooth through its keys and never past one (Fritsch-Carlson), flat at both ends: the workshop's
    /// <c>bundlekit/acting.py</c> Track, so a crossbow's string and lever move here exactly as the reload clips were made to.
    /// </summary>
    public sealed class Track
    {
        private readonly float[] times;
        private readonly float[] values;
        private readonly float[] slopes;

        /// <summary>Time and value by turns.</summary>
        public Track(params float[] keys)
        {
            int count = keys.Length / 2;
            times = new float[count];
            values = new float[count];
            slopes = new float[count];
            for (int i = 0; i < count; i++)
            {
                times[i] = keys[2 * i];
                values[i] = keys[2 * i + 1];
            }
            for (int i = 1; i < count - 1; i++)
                slopes[i] = Slope(i);
        }

        public float At(float time)
        {
            int last = times.Length - 1;
            if (time <= times[0])
                return values[0];
            if (time >= times[last])
                return values[last];
            int i = 0;
            while (time >= times[i + 1])
                i++;
            float h = times[i + 1] - times[i], s = (time - times[i]) / h, r = 1f - s;
            return (1f + 2f * s) * r * r * values[i] + s * r * r * h * slopes[i]
                + s * s * (3f - 2f * s) * values[i + 1] + s * s * (s - 1f) * h * slopes[i + 1];
        }

        private float Slope(int i)
        {
            float before = times[i] - times[i - 1], after = times[i + 1] - times[i];
            float into = (values[i] - values[i - 1]) / before, away = (values[i + 1] - values[i]) / after;
            if (into * away <= 0f)
                return 0f;
            float a = 2f * after + before, b = after + 2f * before;
            return (a + b) / (a / into + b / away);
        }

        /// <summary>0 before <paramref name="from"/>, 1 after <paramref name="to"/>, eased between.</summary>
        public static float Ease(float time, float from, float to) => Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(from, to, time));
    }
}
