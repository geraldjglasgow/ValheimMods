using UnityEngine;

namespace Broadside
{
    /// <summary>
    /// The rule <see cref="KwShipItemFloors"/> stands on tried once a session, as the first launched ship is built, in this
    /// game's own physics with three bodies nothing else can touch (<see cref="Height"/> m up, over every mountain, under the
    /// dungeons): a floor like one of a ship's boxes (vehicle layer, asking for the item layer), a box of the item layer
    /// dropped on it, which must stay on it, and one of the water's layer beside that, which must fall through. When the
    /// water's has fallen <see cref="Fallen"/> m the two are looked at; either wrong, and every ship is given floors of its
    /// own for items. No answer in <see cref="Patience"/> s of physics (another mod holding it still) leaves things as they
    /// are. Local only, gone when done.
    /// </summary>
    public sealed class KwShipItemCheck : MonoBehaviour
    {
        private const float Height = 3500f, Fallen = 1.5f, Patience = 10f, Side = 0.2f, Apart = 1.5f;
        private static bool done;
        private Transform? item, water;
        private float began;

        /// <summary>The trial begun, the first time it is asked for in a session.</summary>
        public static void Once()
        {
            if (done)
                return;
            done = true;
            KwShipBody.Step("Broadside item layer check", Begin);
        }

        private static void Begin()
        {
            GameObject floor = new GameObject("broadside_item_check") { layer = LayerMask.NameToLayer("vehicle") };
            floor.transform.position = new Vector3(0f, Height, 0f);
            floor.AddComponent<Rigidbody>().isKinematic = true;
            BoxCollider box = floor.AddComponent<BoxCollider>();
            (box.size, box.includeLayers) = (new Vector3(4f * Apart, 0.1f, 2f), KwShipItemFloors.Items);
            KwShipItemCheck check = floor.AddComponent<KwShipItemCheck>();
            (check.item, check.water, check.began) = (Dropped("item", -Apart), Dropped("Water", Apart), Time.fixedTime);
        }

        private static Transform Dropped(string layer, float side)
        {
            GameObject made = new GameObject("broadside_item_check_" + layer) { layer = LayerMask.NameToLayer(layer) };
            made.transform.position = new Vector3(side, Height + 0.3f, 0f);
            made.AddComponent<BoxCollider>().size = Vector3.one * Side;
            Rigidbody body = made.AddComponent<Rigidbody>();
            (body.useGravity, body.interpolation) = (true, RigidbodyInterpolation.None);
            return made.transform;
        }

        private void FixedUpdate()
        {
            if (item == null || water == null)
            {
                End(null);
                return;
            }
            float ran = Time.fixedTime - began;
            bool through = water.position.y < Height - Fallen, on = item.position.y > Height;
            if (through)
                End(on ? null : "an item fell through a floor that asks for its layer");
            else if (ran > Patience)
                End(water.position.y > Height && water.position.y < Height + 0.25f ? "the water's layer met a ship's box" : null);
        }

        private void End(string? refused)
        {
            enabled = false;
            foreach (Transform? made in new[] { item, water, transform })
            {
                if (made != null)
                    Destroy(made.gameObject);
            }
            if (refused != null)
                KwShipBody.Step("Broadside item floors", () => KwShipItemFloors.Refuse(refused));
        }
    }
}
