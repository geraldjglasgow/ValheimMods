using UnityEngine;

namespace Broadside
{
    /// <summary>
    /// Sitting on a decoration: the game's own Chair at each of its seat points ("seat0", "seat1"), with the game's sitting
    /// pose. One seat: the chair is the whole piece. Two: each half of it is a chair of its own, aimed at through a box no
    /// one bumps into, so two sit side by side. Aboard, the seat is a ship's (<see cref="KwDecoAboard"/>).
    /// </summary>
    public static class KwDecoSeats
    {
        private const float Reach = 2f;

        public static void Fit(GameObject piece, Transform model)
        {
            Transform? first = model.Find("seat0"), second = model.Find("seat1");
            string name = piece.GetComponent<Piece>().m_name;
            if (first != null && second == null)
                Chair(piece, first, name);
            else if (first != null && second != null)
                foreach (Transform seat in new[] { first, second })
                    Chair(Half(model, seat), seat, name);
        }

        // A box over one half of a bench, 0.7 m along it, from under its seat to a hand over it.
        private static GameObject Half(Transform model, Transform seat)
        {
            GameObject half = new GameObject("sit_" + seat.name) { layer = LayerMask.NameToLayer("piece_nonsolid") };
            half.transform.SetParent(model, false);
            half.transform.localPosition = new Vector3(seat.localPosition.x, 0.42f, 0f);
            half.AddComponent<BoxCollider>().size = new Vector3(0.7f, 0.34f, 0.5f);
            return half;
        }

        private static void Chair(GameObject on, Transform seat, string name)
        {
            Chair chair = on.AddComponent<Chair>();
            (chair.m_name, chair.m_useDistance, chair.m_attachPoint) = (name, Reach, seat);
        }
    }

    /// <summary>
    /// The bunk is a copy of the game's bed: its Bed (claimed, a spawn point, sleeping through the night with the game's own
    /// checks), lying at the drawing's own point, its head aft as the bed's. Aboard it needs no fire
    /// (<see cref="KwBedAboard"/>) and a spawn point set on it moves with the ship (<see cref="KwBedSpawn"/>). The bed's player
    /// base area goes with its other children.
    /// </summary>
    public static class KwDecoBunk
    {
        public const string Source = "bed";

        public static void Fit(GameObject piece, Transform model) => piece.GetComponent<Bed>().m_spawnPoint = model.Find("spawnpoint");
    }

    /// <summary>
    /// The captain's desk is a copy of the game's cartography table: its MapTable keeps the crew's shared map in the desk's
    /// ZDO as the table does. Its two switches are moved onto the desk: the chart reads the shared map, and opens the player's
    /// own (<see cref="KwDecoChart"/>); the ink and quill write to it.
    /// </summary>
    public static class KwDecoDesk
    {
        public const string Source = "piece_cartographytable";

        public static void Fit(GameObject piece, Transform model)
        {
            MapTable table = piece.GetComponent<MapTable>();
            string name = piece.GetComponent<Piece>().m_name;
            table.m_name = name;
            Move(table.m_readSwitch, model, new Vector3(0f, 0.17f, 0.81f), new Vector3(0.7f, 0.95f, 0.12f), name);
            Move(table.m_writeSwitch, model, new Vector3(0.12f, -0.59f, 0.87f), new Vector3(0.34f, 0.34f, 0.24f), name);
            table.m_readSwitch.gameObject.AddComponent<KwDecoChart>();
        }

        // A switch of the table's on a box of the desk's (kit middle and size), aimed at but never bumped into.
        private static void Move(Switch part, Transform model, Vector3 middle, Vector3 size, string name)
        {
            Transform at = part.transform;
            at.SetParent(model, false);
            at.SetLocalPositionAndRotation(KwMesh.ToUnity(middle), Quaternion.identity);
            at.localScale = Vector3.one;
            part.gameObject.layer = LayerMask.NameToLayer("piece_nonsolid");
            part.m_name = name;
            BoxCollider box = part.GetComponent<BoxCollider>() ?? part.gameObject.AddComponent<BoxCollider>();
            (box.center, box.size) = (Vector3.zero, new Vector3(size.y, size.z, size.x));
        }
    }

    /// <summary>
    /// Using the desk's chart opens the player's own map as well, after the game has read the shared one into it. Local to the
    /// player who uses it; nothing where the world has no map, or on a ward he has no access to.
    /// </summary>
    public sealed class KwDecoChart : MonoBehaviour
    {
        private void Start()
        {
            Switch chart = GetComponent<Switch>();
            if (chart != null)
                chart.m_onUse += Open;
        }

        private bool Open(Switch caller, Humanoid user, ItemDrop.ItemData item)
        {
            if (item == null && user == Player.m_localPlayer && Minimap.instance != null && !Game.m_noMap && PrivateArea.CheckAccess(transform.position, 0f, false))
                Minimap.instance.SetMapMode(Minimap.MapMode.Large);
            return false;
        }
    }

    /// <summary>The weapon pegs are a copy of the game's upright item stand: one weapon, tool or shield, held in the stand's own ZDO and shown on every screen, hung where the stand hangs it.</summary>
    public static class KwDecoPegs
    {
        public const string Source = "itemstand";

        public static void Fit(GameObject piece, Transform model)
        {
            ItemStand stand = piece.GetComponent<ItemStand>();
            stand.m_name = piece.GetComponent<Piece>().m_name;
            foreach (Transform kept in new[] { stand.m_attachOther, stand.m_dropSpawnPoint })
                kept.SetParent(model, false);
        }
    }

    /// <summary>The ship's bell rings as the dockside's signal bell does (<see cref="KwDockBell"/>): E, every peer sees it swing and hears it.</summary>
    public static class KwDecoBell
    {
        public static void Fit(GameObject piece, Transform model) => piece.AddComponent<KwDockBell>().Label = piece.GetComponent<Piece>().m_name;
    }

    /// <summary>
    /// The galley stove is a copy of the game's iron cooking station: what it cooks, its slots with their smoke and sizzle,
    /// its skill and effects. In place of a fire under it, it burns wood of its own as the game's stone oven does (the same
    /// component's fuel, its amounts and effect the oven's): E on the door feeds it, E on the rail hangs food or takes it off.
    /// While there is wood in it the node <see cref="KwDecoStoveShapes.Fire"/> shows: its coals, a small flame and light
    /// (<see cref="KwDockHearth"/>, found by that name) and the warmth of a hearth, 4 m round it. No fire to spread, no burn
    /// area, no smoke under the deck. All of it in the game's own ZDO keys, its owner cooking, every peer drawing.
    /// </summary>
    public static class KwDecoGalley
    {
        public const string Source = "piece_cookingstation_iron";
        private const string Oven = "piece_oven";
        private const float Warmth = 4f;
        private const int Slots = 4;

        public static void Fit(GameObject piece, Transform model)
        {
            CookingStation station = piece.GetComponent<CookingStation>();
            station.m_name = piece.GetComponent<Piece>().m_name;
            station.m_slots = Hung(station.m_slots, model);
            station.m_burntPS = System.Array.ConvertAll(Hung(System.Array.ConvertAll(station.m_burntPS, p => p.transform), model), t => t.GetComponent<ParticleSystem>());
            Fuel(station);
            station.m_addFuelSwitch = Aimed(model, "add_fuel", station.m_name);
            station.m_addFoodSwitch = Aimed(model, "add_food", station.m_name);
            Transform fire = model.Find(KwDecoStoveShapes.Fire);
            Warm(fire);
            fire.gameObject.SetActive(false);
            station.m_haveFireObject = fire.gameObject;
            KwDockHearth flame = piece.AddComponent<KwDockHearth>();
            (flame.FireScale, flame.LightRange) = (0.15f, 5f);
            piece.GetComponent<WearNTear>().m_burnable = false;
        }

        // The first four of the station's places along the stove's rail, each turned as the station has it.
        private static Transform[] Hung(Transform[] places, Transform model)
        {
            Transform[] kept = new Transform[Mathf.Min(Slots, places.Length)];
            for (int i = 0; i < kept.Length; i++)
            {
                kept[i] = places[i];
                kept[i].SetParent(model, false);
                kept[i].localPosition = KwMesh.ToUnity(new Vector3(0.04f, KwDecoStoveShapes.Slot(i), KwDecoStoveShapes.RailHeight));
            }
            return kept;
        }

        // Its own wood, as the game's oven burns it, and no fire under it asked for.
        private static void Fuel(CookingStation station)
        {
            CookingStation? oven = ZNetScene.instance.GetPrefab(Oven)?.GetComponent<CookingStation>();
            if (oven == null || oven.m_fuelItem == null)
                throw new System.InvalidOperationException($"the game's {Oven} has no fuel to go by");
            (station.m_requireFire, station.m_fireCheckPoints) = (false, new Transform[0]);
            (station.m_useFuel, station.m_useFueldWhileEmpty, station.m_fuelItem) = (true, true, oven.m_fuelItem);
            (station.m_maxFuel, station.m_secPerFuel, station.m_fuelAddedEffects) = (oven.m_maxFuel, oven.m_secPerFuel, oven.m_fuelAddedEffects);
        }

        private static Switch Aimed(Transform model, string box, string name)
        {
            Switch part = model.Find(box).gameObject.AddComponent<Switch>();
            part.m_name = name;
            return part;
        }

        // Warm to stand by and to rest near, as a hearth is: the game's heat, nothing that burns.
        private static void Warm(Transform fire)
        {
            GameObject warmth = new GameObject("warmth") { layer = LayerMask.NameToLayer("character_trigger") };
            warmth.transform.SetParent(fire, false);
            SphereCollider ball = warmth.AddComponent<SphereCollider>();
            (ball.isTrigger, ball.radius) = (true, Warmth);
            warmth.AddComponent<EffectArea>().m_type = EffectArea.Type.Heat | EffectArea.Type.Fire;
        }
    }
}
