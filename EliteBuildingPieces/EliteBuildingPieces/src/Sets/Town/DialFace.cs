using System;
using Translations;
using UnityEngine;
using UnityEngine.Rendering;

namespace EliteBuildingPieces.Sets.Town
{
    /// <summary>
    /// A dial's moving parts and its words: the plate turned to the world's north, the shadow to the hour the game's sky shows
    /// (sun by day, moon by night), the pointer to tonight's moon. All of it follows from the world's clock, which every
    /// player shares, so there is nothing to keep or send. The game has no phases of the moon in its sky: here one
    /// moon lasts eight nights, counted from the first day.
    /// </summary>
    public sealed class DialFace : MonoBehaviour, Hoverable
    {
        private const float Every = 0.5f;

        /// <summary>It tells the hours of the night; set on the prefab.</summary>
        public bool m_night;

        private Transform plate, shade, moon;
        private string title;

        public static Action<GameObject> Fit(bool night) => piece => piece.AddComponent<DialFace>().m_night = night;

        private void Start()
        {
            title = GetComponent<Piece>().m_name;
            // Not the ghost in a builder's hands, and nothing to see on a dedicated server.
            if (!TryGetComponent(out ZNetView view) || !view.IsValid() || SystemInfo.graphicsDeviceType == GraphicsDeviceType.Null)
                return;
            plate = transform.Find(DialShape.Plate);
            shade = plate.Find(DialShape.Shade);
            moon = plate.Find(DialShape.Moon);
            plate.rotation = Quaternion.identity;
            InvokeRepeating(nameof(Turn), 0f, Every);
        }

        private void Turn()
        {
            if (EnvMan.instance == null)
                return;
            bool lit = Lit;
            if (shade.gameObject.activeSelf != lit)
                shade.gameObject.SetActive(lit);
            if (lit)
            {
                Vector3 way = DialShape.Way(Hour);
                shade.localRotation = Quaternion.LookRotation(way, Vector3.up);
                shade.localScale = new Vector3(1f, 1f, DialShape.Stretch(way));
            }
            if (moon != null)
                moon.localRotation = Quaternion.Euler(0f, 180f + Phase * 360f / DialShape.Moons, 0f);
        }

        /// <summary>The hour as the sky shows it: the sun rises at 6 and sets at 18.</summary>
        private static float Hour => EnvMan.instance.GetDayFraction() * 24f;

        /// <summary>The light it is made for is up.</summary>
        private bool Lit => m_night != (Hour >= 6f && Hour <= 18f);

        private static int Phase => EnvMan.instance.GetCurrentDay() % DialShape.Moons;

        public string GetHoverName() => title;

        public float GetHoverOffset() => 0f;

        public string GetHoverText()
        {
            if (EnvMan.instance == null)
                return "";
            string name = Localization.instance.Localize(title), day = Lang.Format("ebp_town_dial_day", EnvMan.instance.GetCurrentDay());
            string text = name + "\n" + day + ", " + (Lit ? Clock() : Lang.Get(m_night ? "ebp_town_dial_nomoon" : "ebp_town_dial_nosun"));
            return m_night ? text + "\n" + Lang.Get("ebp_town_moon_" + Phase) : text;
        }

        // To five minutes, as well as one can read a shadow.
        private static string Clock()
        {
            int minutes = Mathf.FloorToInt(Hour * 12f) * 5 % 1440;
            return $"{minutes / 60:00}:{minutes % 60:00}";
        }
    }
}
