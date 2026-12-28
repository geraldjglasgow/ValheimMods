using UnityEngine;

namespace Broadside
{
    /// <summary>
    /// The deck hoist (<c>BS_aboard_hoist</c>): a small swinging derrick for a launched ship's deck, lifting a crate between
    /// the deck and a dock, the water or another deck. It is the cargo crane in small (<see cref="KwCrane"/>,
    /// <see cref="KwCraneRig"/>, unchanged but for how far its boom slides and its name): worked with E by one at a time, the
    /// same keys, the same crates, the same hand-over off a deck and onto one, its state in the crane's own ZDO keys on
    /// itself. The crane finds everything from its parts' places each frame, so it works on a deck that moves; its parts are
    /// made in code to the crane's contract (<c>Crane/CRANE.md</c>, "Crane model contract"): <see cref="KwHoistShapes"/>.
    /// Its boxes are its foot and mast only, still while it swings.
    /// </summary>
    public sealed class KwHoists : IKwAboardSet
    {
        public const string Id = "hoist", Label = "Deck hoist";

        /// <summary>How far its traveller slides out along the jib (the crane's boom: 8.5 m).</summary>
        public const float Slide = 3.3f;

        public int Order => 3;

        public KwAboardDef[] Pieces() => new[]
        {
            new KwAboardDef(Id, Label, Build)
            {
                Description = "A small swinging derrick for a launched ship's deck. Work it with E as the cargo crane is worked: it lifts a crate with everything inside, " +
                    "up to 5 m out from its mast, between the deck, a dock, the water and another deck. Lower a crate gently: dropped from over 2 m it breaks.",
                Cost = new[] { ("FineWood", 12), ("RoundLog", 4), ("Bronze", 4), ("LeatherScraps", 8) },
                Health = 600f,
            },
        };

        private static void Build(GameObject piece, GameObject model)
        {
            Transform root = piece.transform;
            KwArmMeshes.Child(model.transform, "step", KwHoistShapes.Step, KwLook.Planks);
            KwArmMeshes.Child(model.transform, "irons", KwHoistShapes.StepIrons, KwLook.Bronze);
            Transform turn = KwCannonBody.Node(root, "turn", Vector3.zero);
            KwArmMeshes.Child(turn, "spars", KwHoistShapes.Spars, KwLook.FineWood);
            KwArmMeshes.Child(turn, "bands", KwHoistShapes.Bands, KwLook.Bronze);
            KwCannonBody.Node(turn, "operator", KwHoistShapes.Operator);
            KwCannonBody.Node(turn, "mast_pulley", KwHoistShapes.Pulley);
            KwCannonBody.Node(turn, "drum_rope", KwHoistShapes.DrumAt + new Vector3(KwHoistShapes.Drum, 0f, 0f));
            Works(turn);
            Traveller(turn);
            Head(root);
            KwCannonBody.Box(root, new Vector3(0f, 0f, 0.1f), new Vector3(0.7f, 0.7f, 0.2f));
            KwCannonBody.Box(root, new Vector3(0f, 0f, 2f), new Vector3(0.24f, 0.24f, 3.8f));
            KwCargoModel.Line(root, KwCraneRig.RopeName, ZNetScene.instance);
            piece.AddComponent<KwCraneRig>().MostSlide = Slide;
            piece.AddComponent<KwCrane>().Title = Label;
        }

        // The windlass, its gears and the controls, each about its own axle, with the grips the operator's fists go to.
        private static void Works(Transform turn)
        {
            Part(turn, "drum", KwHoistShapes.DrumAt, KwHoistShapes.DrumShape, KwLook.FineWood);
            Part(turn, "gear_drum", KwHoistShapes.DrumAt, b => KwHoistShapes.Gear(b, 0.07f, 7), KwLook.Bronze);
            Part(turn, "gear_crank", KwHoistShapes.CrankAt, b => KwHoistShapes.Gear(b, 0.21f, 21), KwLook.FineWood);
            Transform crank = Part(turn, "ctl_hoist", KwHoistShapes.CrankAt, KwHoistShapes.Crank, KwLook.Bronze);
            KwCannonBody.Node(crank, "grip_hoist", KwHoistShapes.CrankGrip);
            Part(turn, "gear_slew", new Vector3(0.24f, 0f, 0.2f), KwHoistShapes.Pinion, KwLook.Bronze);
            foreach ((string name, string grip, float side) in new[] { ("ctl_slew", "grip_slew", 1f), ("ctl_boom", "grip_boom", -1f) })
                KwCannonBody.Node(Part(turn, name, new Vector3(-0.26f, side * 0.17f, 1f), KwHoistShapes.Lever, KwLook.Bronze), grip, new Vector3(0f, 0f, 0.27f));
            KwCannonBody.Node(Part(turn, "ctl_hook", new Vector3(-0.2f, -0.29f, 1f), KwHoistShapes.Latch, KwLook.Bronze), "grip_hook", new Vector3(0f, 0f, 0.13f));
        }

        // What slides along the jib, the rope's end hanging from it.
        private static void Traveller(Transform turn)
        {
            Transform boom = Part(turn, "boom", KwHoistShapes.TravellerAt, KwHoistShapes.Traveller, KwLook.Bronze);
            Part(boom, "gear_boom", new Vector3(0f, 0f, 0.1f), KwHoistShapes.Roller, KwLook.Bronze);
            KwCannonBody.Node(boom, "tip", new Vector3(0f, 0f, -0.16f));
        }

        private static void Head(Transform root)
        {
            Transform head = Part(root, "head", KwHoistShapes.TravellerAt + new Vector3(0f, 0f, -0.16f - KwHoistShapes.RestDrop), KwHoistShapes.Block, KwLook.FineWood);
            KwArmMeshes.Child(head, "iron", KwHoistShapes.Hook, KwLook.Bronze);
            KwCannonBody.Node(head, "hook", new Vector3(0f, 0f, -KwHoistShapes.HookDepth));
        }

        private static Transform Part(Transform parent, string name, Vector3 at, System.Action<MeshBuilder> shape, KwLook look)
        {
            Transform node = KwCannonBody.Node(parent, name, at);
            KwArmMeshes.Child(node, name + "_look", shape, look);
            return node;
        }
    }
}
