using EliteBuildingPieces.Sets.Crossings;
using UnityEngine;

namespace EliteBuildingPieces.Sets.Grounds
{
    /// <summary>
    /// The fountain's running water on a player's own game: it rises at the top, falls from the bowl's four lips into the basin and
    /// splashes there, in the drops the game's hot tub splashes with, and sounds like water at a raft's logs. Made when the
    /// player first comes near and switched off when they leave. It always runs, so there is nothing to save or send.
    /// </summary>
    public sealed class FountainFlow : MonoBehaviour
    {
        private const string Tub = "piece_bathtub", Drops = "_Enabled/RightSplash";
        private const float Near = 45f, LookEvery = 1f, Loud = 0.32f;

        private GameObject flow;
        private AudioSource sound;

        /// <summary>What the copy of the game's stone gets.</summary>
        public static void Dress(GameObject piece)
        {
            piece.AddComponent<FountainFlow>();
            piece.AddComponent<WaterLook>();
            Piece own = piece.GetComponent<Piece>();
            (own.m_clipGround, own.m_extraPlacementDistance) = (true, 3);
        }

        private void Start()
        {
            ZNetView view = GetComponent<ZNetView>();
            if (!RopeBridge.Headless && view != null && view.IsValid())
                InvokeRepeating(nameof(Look), Random.Range(0.1f, 0.6f), LookEvery);
        }

        private void Look()
        {
            Camera eye = Utils.GetMainCamera();
            bool near = eye != null && (eye.transform.position - transform.position).sqrMagnitude < Near * Near;
            if (near && flow == null)
                Make();
            if (flow != null && flow.activeSelf != near)
                flow.SetActive(near);
            if (near && sound != null && !sound.isPlaying)
            {
                sound.volume = Loud;
                sound.Play();
            }
        }

        private void Make()
        {
            flow = new GameObject("ebp_fountain_flow");
            flow.SetActive(false);
            flow.transform.SetParent(transform, false);
            GameObject tub = ZNetScene.instance.GetPrefab(Tub);
            Transform drops = tub != null ? tub.transform.Find(Drops) : null;
            Material water = drops != null && drops.TryGetComponent(out ParticleSystemRenderer theirs) ? theirs.sharedMaterial : null;
            if (water != null)
                Run(water);
            sound = LentSound.Loop(LentSound.Raft, LentSound.Lapping, flow.transform, Vector3.up * 0.5f, 1.3f, 16f);
        }

        private void Run(Material water)
        {
            // From the lips it falls 1 m: 0.46 s.
            for (int i = 0; i < FountainShape.Lips; i++)
            {
                Quaternion way = Quaternion.Euler(0f, 45f + 360f / FountainShape.Lips * i, 0f);
                ParticleSystem fall = Stream(water, way * new Vector3(0f, FountainShape.High, FountainShape.LipOut), way, 0.46f, 0.75f, 0.15f, 42f);
                Cone(fall, 3f, 0.05f);
            }
            ParticleSystem rise = Stream(water, new Vector3(0f, FountainShape.Spout, 0f), Quaternion.Euler(-90f, 0f, 0f), 0.42f, 1.7f, 0.1f, 34f);
            Cone(rise, 9f, 0.03f);
            ParticleSystem splash = Stream(water, new Vector3(0f, FountainShape.Low + 0.02f, 0f), Quaternion.Euler(-90f, 0f, 0f), 0.24f, 1f, 0.08f, 46f);
            ParticleSystem.ShapeModule ring = splash.shape;
            (ring.shapeType, ring.radius, ring.radiusThickness, ring.randomDirectionAmount) = (ParticleSystemShapeType.Circle, FountainShape.LipOut + 0.33f, 0.12f, 0.4f);
            ring.arcMode = ParticleSystemShapeMultiModeValue.BurstSpread;
            (ring.arcSpread, ring.rotation) = (0.25f, new Vector3(0f, 0f, 45f));
        }

        // Drops from a point, thrown along its z and falling: so long, so fast, so big, so many a second.
        private ParticleSystem Stream(Material water, Vector3 at, Quaternion turn, float lasts, float speed, float size, float rate)
        {
            GameObject made = new GameObject("stream");
            made.transform.SetParent(flow.transform, false);
            made.transform.SetLocalPositionAndRotation(at, turn);
            ParticleSystem stream = made.AddComponent<ParticleSystem>();
            ParticleSystem.MainModule main = stream.main;
            (main.startLifetime, main.startSpeed, main.gravityModifier, main.maxParticles) = (lasts, speed, 1f, 60);
            main.startSize = new ParticleSystem.MinMaxCurve(size * 0.7f, size * 1.2f);
            main.startColor = new Color(0.86f, 0.94f, 1f, 0.5f);
            main.simulationSpace = ParticleSystemSimulationSpace.Local;
            ParticleSystem.EmissionModule emission = stream.emission;
            emission.rateOverTime = rate;
            ParticleSystemRenderer look = made.GetComponent<ParticleSystemRenderer>();
            (look.sharedMaterial, look.renderMode, look.velocityScale, look.lengthScale) = (water, ParticleSystemRenderMode.Stretch, 0.06f, 1.2f);
            return stream;
        }

        private static void Cone(ParticleSystem stream, float angle, float radius)
        {
            ParticleSystem.ShapeModule shape = stream.shape;
            (shape.shapeType, shape.angle, shape.radius) = (ParticleSystemShapeType.Cone, angle, radius);
        }
    }
}
