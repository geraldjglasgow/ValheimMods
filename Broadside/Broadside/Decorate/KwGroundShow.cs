using System.Collections.Generic;
using UnityEngine;

namespace Broadside
{
    /// <summary>
    /// The ground work of the layout that shows, drawn before it is done (DECORATE.md, "Worn ground"): a see-through skin a
    /// hand over the ground, brown where dirt will show (as strongly as it will) and pale where the ground will be levelled,
    /// lying at the height it will have. One mesh, made again only when what shows changes. Only drawn, on this player's
    /// screen, on the ghost layer.
    /// </summary>
    public static class KwGroundShow
    {
        private const float Over = 0.06f, DirtShows = 0.6f, LevelShows = 0.22f;
        private static readonly Color Dirt = new Color(0.33f, 0.21f, 0.11f), Pale = new Color(0.95f, 0.85f, 0.55f);
        private static readonly List<Vector3> corners = new List<Vector3>();
        private static readonly List<Color> colours = new List<Color>();
        private static readonly List<int> triangles = new List<int>();
        private static GameObject? skin;
        private static Mesh? mesh;

        public static void Show(KwGroundMap map, KwDecorSoil soil)
        {
            if (!map.Any)
            {
                Hide();
                return;
            }
            GameObject drawn = Skin();
            corners.Clear();
            colours.Clear();
            triangles.Clear();
            for (int z = map.Z0; z < map.Z0 + map.Deep; z++)
            {
                for (int x = map.X0; x < map.X0 + map.Wide; x++)
                    Corner(map, soil, x, z);
            }
            Squares(map);
            mesh!.Clear();
            mesh.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32;
            mesh.SetVertices(corners);
            mesh.SetColors(colours);
            mesh.SetTriangles(triangles, 0);
            mesh.RecalculateBounds();
            drawn.SetActive(true);
        }

        public static void Hide()
        {
            if (skin != null && skin.activeSelf)
                skin.SetActive(false);
        }

        // A point of the skin: its height as it will be (looked up only where something shows round it), its colour.
        private static void Corner(KwGroundMap map, KwDecorSoil soil, int x, int z)
        {
            float dirt = map.Dirt(x, z);
            float? level = map.Height(x, z);
            Color colour = dirt > 0f ? Dirt : Pale;
            colour.a = dirt > 0f ? dirt * DirtShows : level != null ? LevelShows : 0f;
            bool needed = colour.a > 0f || Beside(map, x, z);
            corners.Add(new Vector3(x, (level ?? (needed ? soil.Natural(x, z).Y : 0f)) + Over, z));
            colours.Add(colour);
        }

        private static bool Shows(KwGroundMap map, int x, int z) => map.Dirt(x, z) > 0f || map.Height(x, z) != null;

        private static bool Beside(KwGroundMap map, int x, int z)
        {
            for (int dx = -1; dx <= 1; dx++)
            {
                for (int dz = -1; dz <= 1; dz++)
                {
                    if (Shows(map, x + dx, z + dz))
                        return true;
                }
            }
            return false;
        }

        // The squares with a corner that shows, split as the game splits its ground.
        private static void Squares(KwGroundMap map)
        {
            for (int j = 0; j + 1 < map.Deep; j++)
            {
                for (int i = 0; i + 1 < map.Wide; i++)
                {
                    int a = j * map.Wide + i, b = a + 1, c = a + map.Wide, d = c + 1;
                    if (colours[a].a + colours[b].a + colours[c].a + colours[d].a <= 0f)
                        continue;
                    triangles.AddRange(new[] { a, c, b, b, c, d });
                }
            }
        }

        private static GameObject Skin()
        {
            if (skin != null)
                return skin;
            skin = new GameObject("BS_decor_ground") { layer = Mathf.Max(0, LayerMask.NameToLayer("ghost")) };
            Object.DontDestroyOnLoad(skin);
            mesh = new Mesh { name = "BS_decor_ground" };
            mesh.MarkDynamic();
            skin.AddComponent<MeshFilter>().sharedMesh = mesh;
            MeshRenderer renderer = skin.AddComponent<MeshRenderer>();
            Shader shader = Shader.Find("Sprites/Default") ?? Shader.Find("UI/Default");
            renderer.sharedMaterial = new Material(shader) { renderQueue = 2990 };
            (renderer.shadowCastingMode, renderer.receiveShadows) = (UnityEngine.Rendering.ShadowCastingMode.Off, false);
            return skin;
        }
    }
}
