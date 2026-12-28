using UnityEngine;

namespace Broadside
{
    /// <summary>
    /// A harpoon mount's line drawn, on a screen only, from what the line holds as this game sees it: the game's rope from
    /// the bow's end to the harpoon, hanging the more the slacker it is, the harpoon standing in the creature's near side
    /// (its own model), and the reel turning as the line goes out and comes in. Nothing is sent or kept.
    /// </summary>
    public sealed class KwHarpoonLook
    {
        private readonly Vector3[] points = new Vector3[KwTrawlLines.Points];
        private LineRenderer? line;
        private GameObject? stuck;
        private Transform? reel;
        private Quaternion rest = Quaternion.identity;
        private float turned, was;
        private bool shown;

        public void Draw(KwHarpoonLine owner, Character? fish, float length)
        {
            if (fish == null)
            {
                Hide();
                return;
            }
            Vector3 from = owner.Arm.Muzzle.position, middle = fish.GetCenterPoint(), way = (middle - from).normalized;
            Vector3 at = middle - way * (fish.GetRadius() * 0.7f);
            line ??= KwCargoModel.Line(owner.transform, "bs_harpoon_line", ZNetScene.instance);
            Stick(owner, at, way);
            float far = Vector3.Distance(from, at), slack = Mathf.Clamp(length - Vector3.Distance(from, middle), 0f, length);
            if (line != null)
                KwTrawlLines.Sagged(line, points, from, at - way * KwHarpoonShape.Tail, Mathf.Min(3f, 0.6f * Mathf.Sqrt(slack * Mathf.Max(1f, far))));
            Wind(owner, far);
            shown = true;
        }

        public void Destroy()
        {
            if (stuck != null)
                Object.Destroy(stuck);
        }

        // The harpoon in the creature's near side, its point toward the middle: a copy of the item's model, made once.
        private void Stick(KwHarpoonLine owner, Vector3 at, Vector3 way)
        {
            if (stuck == null)
            {
                Transform? model = KwItems.Prefab(owner.Tier.Item)?.transform.Find(KwItemModel.AttachName);
                if (model == null)
                    return;
                stuck = Object.Instantiate(model.gameObject);
                foreach (Collider collider in stuck.GetComponentsInChildren<Collider>(true))
                    Object.Destroy(collider);
            }
            if (!stuck.activeSelf)
                stuck.SetActive(true);
            stuck.transform.SetPositionAndRotation(at, Quaternion.LookRotation(way));
        }

        // The reel turned by the line that has gone out or come in since the last frame.
        private void Wind(KwHarpoonLine owner, float far)
        {
            if (reel == null)
            {
                reel = owner.Arm.Frame!.Yaw.Find(KwHarpoonBody.ReelName);
                if (reel == null)
                    return;
                rest = reel.localRotation;
            }
            if (shown)
                turned = Mathf.Repeat(turned + (far - was) / KwHarpoonShape.ReelRadius * Mathf.Rad2Deg, 360f);
            was = far;
            reel.localRotation = rest * Quaternion.Euler(turned, 0f, 0f);
        }

        private void Hide()
        {
            if (!shown)
                return;
            shown = false;
            if (line != null)
                line.positionCount = 0;
            if (stuck != null)
                stuck.SetActive(false);
        }
    }
}
