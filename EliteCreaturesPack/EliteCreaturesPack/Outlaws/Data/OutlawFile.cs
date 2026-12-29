using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace EliteCreaturesPack.Outlaws.Data
{
    /// <summary>
    /// Everything of one outlaw that is ours, read from the mod's own resources: his skeleton, the numbers that reshape
    /// the game's player body into his, his clothes and weapons, and his clips. Written by the workshop
    /// (ValheimAssets Outlaws/ecp_outlaws/src/bench_export.py). Holds nothing of the game's: the body, beard and animal
    /// head are made from the game's own meshes when a world loads (<see cref="Build.OutlawLook"/>).
    /// </summary>
    public sealed class OutlawFile
    {
        private static readonly Dictionary<string, OutlawFile> read = new Dictionary<string, OutlawFile>();

        public float Size, Floor;
        public string[] Bones = null!;
        public int[] Up = null!;
        public Vector3[] At = null!;
        public Quaternion[] Turn = null!;

        /// <summary>A 4 x 4 matrix a bone, row by row, in the workshop's axes: where the shape moves what hangs on it.</summary>
        public float[] Shape = null!;

        /// <summary>Soft swellings (a belly): centre, radii, then a push, or a point to push away from and how far.</summary>
        public readonly List<float[]> Bumps = new List<float[]>();
        public Color Tint, Hair;

        /// <summary>The game's beard he wears, by number; 0 for none.</summary>
        public int Beard;
        public readonly List<OutlawPart> Worn = new List<OutlawPart>(), Held = new List<OutlawPart>();
        public readonly Dictionary<string, OutlawMove> Moves = new Dictionary<string, OutlawMove>();

        /// <summary>One outlaw's file, read once a session.</summary>
        public static OutlawFile Of(string who)
        {
            if (!read.TryGetValue(who, out OutlawFile file))
            {
                using Stream stream = Open($"ecp_outlaw_{who}.bin");
                using var reader = new BinaryReader(stream);
                read[who] = file = new OutlawFileReader(reader).Read();
            }
            return file;
        }

        /// <summary>A resource of the outlaws' folder.</summary>
        public static Stream Open(string name) =>
            typeof(OutlawFile).Assembly.GetManifestResourceStream("EliteCreaturesPack.outlaws." + name)
            ?? throw new FileNotFoundException($"the mod carries no {name}");

        public int Bone(string name) => System.Array.IndexOf(Bones, name);
    }
}
