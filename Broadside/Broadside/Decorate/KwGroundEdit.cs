using System.Collections.Generic;
using UnityEngine;

namespace Broadside
{
    /// <summary>One terrain point asked of a terrain compiler: its number, the world height it is brought to (NaN: as it lies) and how much dirt shows there (0: as it is).</summary>
    public readonly struct KwGroundPoint
    {
        public KwGroundPoint(int index, float height, float dirt)
        {
            (Index, Height, Dirt) = (index, height, dirt);
        }

        public int Index { get; }
        public float Height { get; }
        public float Dirt { get; }
    }

    /// <summary>
    /// One terrain point as a compiler held it before the work, and what the work made of it, so it is put back only where
    /// nobody has touched it since.
    /// </summary>
    public readonly struct KwGroundWas
    {
        public KwGroundWas(KwGroundPoint made, bool moved, float level, float smooth, bool painted, Color paint)
        {
            (Made, Moved, Level, Smooth, Painted, Paint) = (made, moved, level, smooth, painted, paint);
        }

        public KwGroundPoint Made { get; }

        /// <summary>The compiler's own values: whether the height was changed, by how much, whether it was painted, with what.</summary>
        public bool Moved { get; }
        public float Level { get; }
        public float Smooth { get; }
        public bool Painted { get; }
        public Color Paint { get; }
    }

    /// <summary>
    /// The ground work as it is sent to the owner of one of the game's terrain compilers (<see cref="KwGroundOwner"/>): points
    /// to work, or points to put back, with the middle and reach of it all (the grass there grows again on every peer). Read
    /// and written in one place; the first number is its kind.
    /// </summary>
    public static class KwGroundEdit
    {
        public const int Work = 1, Back = 2;

        public static ZPackage Write(List<KwGroundPoint> points, Vector3 middle, float reach)
        {
            ZPackage package = Head(Work, middle, reach, points.Count);
            foreach (KwGroundPoint point in points)
                Write(package, point);
            return package;
        }

        public static ZPackage Write(List<KwGroundWas> points, Vector3 middle, float reach)
        {
            ZPackage package = Head(Back, middle, reach, points.Count);
            foreach (KwGroundWas was in points)
            {
                Write(package, was.Made);
                package.Write(was.Moved);
                package.Write(was.Level);
                package.Write(was.Smooth);
                package.Write(was.Painted);
                foreach (float part in new[] { was.Paint.r, was.Paint.g, was.Paint.b, was.Paint.a })
                    package.Write(part);
            }
            return package;
        }

        private static ZPackage Head(int kind, Vector3 middle, float reach, int count)
        {
            ZPackage package = new ZPackage();
            package.Write(kind);
            package.Write(middle);
            package.Write(reach);
            package.Write(count);
            return package;
        }

        private static void Write(ZPackage package, KwGroundPoint point)
        {
            package.Write(point.Index);
            package.Write(point.Height);
            package.Write(point.Dirt);
        }

        public static KwGroundPoint ReadPoint(ZPackage package) => new KwGroundPoint(package.ReadInt(), package.ReadSingle(), package.ReadSingle());

        public static KwGroundWas ReadWas(ZPackage package) =>
            new KwGroundWas(ReadPoint(package), package.ReadBool(), package.ReadSingle(), package.ReadSingle(), package.ReadBool(),
                new Color(package.ReadSingle(), package.ReadSingle(), package.ReadSingle(), package.ReadSingle()));
    }
}
