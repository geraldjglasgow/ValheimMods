using System;
using System.Collections.Generic;
using UnityEngine;

namespace Broadside
{
    /// <summary>
    /// A launched ship from far off drawn as its hull, decks, railings, masts and sails only (2026-12-25): past
    /// <see cref="Far"/> m from this screen's camera (from the hull's end nearest it, near enough) its fittings (rudder and
    /// its gear, hatches, doors, ladders, wheel, windlass, hung shields, name boards), every rope, lashing and block, and the
    /// small pieces built aboard are not drawn; back within <see cref="Near"/> m they are again. A sail's cloth, gaff and
    /// boom, a jib and its club and the pennant stay, and so does a piece aboard over <see cref="Big"/> m. By the renderers'
    /// <c>forceRenderingOff</c>, which leaves whatever switches them on and off alone. Looked at twice a second; nothing
    /// changes but what is drawn, never on a dedicated server (added with the ship's look, <see cref="KwShipLook"/>).
    /// </summary>
    public sealed class KwShipFar : MonoBehaviour
    {
        public const float Far = 120f, Near = 110f;
        private const float Every = 0.5f, Big = 4f;
        private static readonly string[] Kept = { KwSailDress.ClothName, KwSailDress.GaffName, "boom", "club", KwPennant.Name };

        private readonly List<Renderer> hidden = new List<Renderer>(), found = new List<Renderer>();
        private KwShipBody? body;
        private KwShipRiders? riders;
        private float next;
        private int carried;

        /// <summary>Whether the ship is drawn as from far off now.</summary>
        public bool Away { get; private set; }

        public static void Add(Transform visual)
        {
            KwShipBody? body = visual.GetComponentInParent<KwShipBody>();
            if (body == null || body.GetComponent<KwShipFar>() != null)
                return;
            KwShipFar far = body.gameObject.AddComponent<KwShipFar>();
            (far.body, far.riders, far.next) = (body, body.GetComponent<KwShipRiders>(), Time.time + UnityEngine.Random.value * Every);
        }

        private void Update()
        {
            if (Time.time < next || body == null || !body.Built)
                return;
            next = Time.time + Every;
            Camera? eye = Utils.GetMainCamera();
            if (eye == null)
                return;
            float off = Vector3.Distance(eye.transform.position, transform.position) - (body.Hull != null ? body.Hull.Length / 2f : 0f);
            bool away = off > (Away ? Near : Far);
            if (away && (!Away || riders != null && riders.Riders.Count != carried))
                Hide();
            else if (!away && Away)
                Show();
        }

        private void Hide()
        {
            Away = true;
            transform.Find(KwShipPrefab.Fittings)?.GetComponentsInChildren(true, found);
            foreach (Renderer renderer in found)
            {
                if (!(renderer is MeshRenderer) || !Array.Exists(Kept, name => renderer.name.StartsWith(name, StringComparison.Ordinal)))
                    Off(renderer);
            }
            carried = riders != null ? riders.Riders.Count : 0;
            for (int i = 0; i < carried; i++)
            {
                riders!.Riders[i].GetComponentsInChildren(true, found);
                if (!found.Exists(r => r is MeshRenderer && r.bounds.size.magnitude > Big))
                    found.ForEach(Off);
            }
            found.Clear();
        }

        // Not one hidden already (an edit's window hides parts the same way, and shows them again itself).
        private void Off(Renderer renderer)
        {
            if (renderer.forceRenderingOff)
                return;
            renderer.forceRenderingOff = true;
            hidden.Add(renderer);
        }

        private void Show()
        {
            Away = false;
            foreach (Renderer renderer in hidden)
            {
                if (renderer != null)
                    renderer.forceRenderingOff = false;
            }
            hidden.Clear();
        }

        /// <summary>A piece let go of the ship: drawn again.</summary>
        public void Let(Transform piece)
        {
            if (!Away)
                return;
            piece.GetComponentsInChildren(true, found);
            foreach (Renderer renderer in found)
            {
                if (hidden.Remove(renderer))
                    renderer.forceRenderingOff = false;
            }
            found.Clear();
        }

        private void OnDestroy() => Show();
    }
}
