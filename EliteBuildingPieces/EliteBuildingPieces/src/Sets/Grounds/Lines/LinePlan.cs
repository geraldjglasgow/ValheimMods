using System.Collections.Generic;
using Translations;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Grounds
{
    /// <summary>
    /// A line as it would hang between two posts (<see cref="FerryPlan"/>, <see cref="ZipPlan"/>), and why it cannot
    /// (<see cref="Why"/>). Worked out on the looking player's game only, as the rope bridge's plan is; what is hung is what was
    /// shown.
    /// </summary>
    public abstract class LinePlan
    {
        protected LinePlan(LinePost from, LinePost to)
        {
            (Start, End) = (from, to);
            (From, To) = (from.transform.position, to.transform.position);
            Way = new Vector3(To.x - From.x, 0f, To.z - From.z);
            Run = Way.magnitude;
            Way = Run > 0.01f ? Way / Run : Vector3.forward;
        }

        public LinePost Start { get; }
        public LinePost End { get; }

        /// <summary>The feet of the two posts.</summary>
        public Vector3 From { get; }
        public Vector3 To { get; }

        /// <summary>The level way from the first to the second, and the metres between them.</summary>
        public Vector3 Way { get; }
        public float Run { get; }
        public float Length => Vector3.Distance(From, To);

        /// <summary>Why it cannot hang, in the player's words; null when it can.</summary>
        public string Why { get; protected set; }

        /// <summary>The prefab of what hangs.</summary>
        public abstract string Prefab { get; }

        /// <summary>What it costs: items and amounts, all given back.</summary>
        public abstract (string Item, int Amount)[] Cost { get; }

        /// <summary>A point of its rope in the world, 0 at the first post and 1 at the second.</summary>
        public abstract Vector3 Rope(float along);

        /// <summary>Writes what the line has to know beyond its two ends.</summary>
        public virtual void Save(ZDO zdo)
        {
        }

        public Vector3 Middle => (From + To) * 0.5f;
        public Quaternion Turn => Quaternion.LookRotation(Way);

        /// <summary>The cost as the game's own requirements.</summary>
        public Piece.Requirement[] Requirements() => Requirements(Cost);

        public static Piece.Requirement[] Requirements((string Item, int Amount)[] cost)
        {
            List<Piece.Requirement> made = new List<Piece.Requirement>();
            foreach ((string item, int amount) in cost)
            {
                GameObject prefab = ObjectDB.instance != null ? ObjectDB.instance.GetItemPrefab(item) : null;
                if (prefab != null)
                    made.Add(new Piece.Requirement { m_resItem = prefab.GetComponent<ItemDrop>(), m_amount = amount, m_recover = true });
            }
            return made.ToArray();
        }

        protected static string Far(float run, float most) => Lang.Format("ebp_grounds_line_far", Mathf.CeilToInt(run), most);
    }
}
