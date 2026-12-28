using System.Collections.Generic;
using UnityEngine;

namespace Broadside
{
    /// <summary>A rectangle in a scene's frame: x to its right, z to its front, metres. Plain arithmetic.</summary>
    public readonly struct KwRect
    {
        public KwRect(float minX, float minZ, float maxX, float maxZ)
        {
            (MinX, MinZ, MaxX, MaxZ) = (minX, minZ, maxX, maxZ);
        }

        public float MinX { get; }
        public float MinZ { get; }
        public float MaxX { get; }
        public float MaxZ { get; }

        public KwRect Grow(float by) => new KwRect(MinX - by, MinZ - by, MaxX + by, MaxZ + by);

        public KwRect Join(KwRect other) =>
            new KwRect(Mathf.Min(MinX, other.MinX), Mathf.Min(MinZ, other.MinZ), Mathf.Max(MaxX, other.MaxX), Mathf.Max(MaxZ, other.MaxZ));

        public float MidX => (MinX + MaxX) / 2f;
        public float MidZ => (MinZ + MaxZ) / 2f;

        /// <summary>
        /// Round a piece's footprint with its origin at a point, turned as a piece's own turn; in a mirrored frame, which puts
        /// the piece at the other side but never mirrors its model, the rectangle whose mirror image it covers.
        /// </summary>
        public static KwRect About(float x, float z, KwDecorFit fit, float yaw, bool mirror)
        {
            float a = yaw * Mathf.Deg2Rad, cos = Mathf.Cos(a), sin = Mathf.Sin(a), side = mirror ? -1f : 1f;
            (float x0, float z0, float x1, float z1) = (float.MaxValue, float.MaxValue, float.MinValue, float.MinValue);
            for (int c = 0; c < 4; c++)
            {
                float px = (c & 1) == 0 ? fit.MinX : fit.MaxX, pz = c < 2 ? fit.MinZ : fit.MaxZ;
                float at = x + side * (px * cos + pz * sin), to = z - px * sin + pz * cos;
                (x0, z0, x1, z1) = (Mathf.Min(x0, at), Mathf.Min(z0, to), Mathf.Max(x1, at), Mathf.Max(z1, to));
            }
            return new KwRect(x0, z0, x1, z1);
        }
    }

    /// <summary>A scene's piece as this game has it: the member, its decoration, its footprint in the scene's frame, plain and mirrored.</summary>
    public sealed class KwScenePiece
    {
        private readonly KwRect plain, mirrored;

        public KwScenePiece(KwSceneMember member, KwDecorKind kind)
        {
            (Member, Kind) = (member, kind);
            plain = KwRect.About(member.X, member.Z, kind.Fit, member.Yaw, false);
            mirrored = KwRect.About(member.X, member.Z, kind.Fit, member.Turned(true), true);
        }

        public KwSceneMember Member { get; }
        public KwDecorKind Kind { get; }

        /// <summary>Its footprint in the scene's frame.</summary>
        public KwRect Rect(bool mirror) => mirror ? mirrored : plain;

        /// <summary>Stands on the ground where the scene puts it (not hung on a wall).</summary>
        public bool Stands => Member.Place != KwDecorPlace.Wall;
    }

    /// <summary>
    /// A scene as this game can build it (<see cref="KwDecorScene"/>): its pieces whose decorations are in the game (a
    /// piece not yet made is left out, and a scene missing one of its core pieces is never placed), the rectangle round
    /// everything that stands, and its core's front and back lines. Worked out once a layout.
    /// </summary>
    public sealed class KwSceneShape
    {
        public KwSceneShape(KwDecorScene scene)
        {
            Scene = scene;
            Valid = true;
            foreach (KwSceneMember member in scene.Members)
            {
                KwDecorKind? kind = KwDecorKind.Find(member.Piece);
                if (kind != null)
                    Pieces.Add(new KwScenePiece(member, kind));
                else if (member.Extra == 0)
                    Valid = false;
            }
            List<KwScenePiece> listed = new List<KwScenePiece>(Pieces);
            Pieces.Sort((a, b) => Turn(a) != Turn(b) ? Turn(a).CompareTo(Turn(b)) : listed.IndexOf(a).CompareTo(listed.IndexOf(b)));
            Measure();
        }

        // Its core first, then the fillers the ground may be levelled for, then what is set down beside them.
        private static int Turn(KwScenePiece piece) => piece.Member.Extra == 0 ? 0 : piece.Kind.Fit.Rest == KwDecorRest.Level ? 1 : 2;

        public KwDecorScene Scene { get; }

        /// <summary>Its pieces in the order they are settled and placed.</summary>
        public List<KwScenePiece> Pieces { get; } = new List<KwScenePiece>();
        public bool Valid { get; private set; }

        /// <summary>Round every standing piece, and round the core's alone.</summary>
        public KwRect Bounds { get; private set; }
        public KwRect Core { get; private set; }

        /// <summary>Whether a piece of its core is big and rigid (it likes level ground).</summary>
        public bool Rigid { get; private set; }

        /// <summary>The core's front and back lines (z).</summary>
        public float Front { get; private set; }
        public float Back { get; private set; }

        private void Measure()
        {
            (KwRect? all, KwRect? core) = (null, null);
            foreach (KwScenePiece piece in Pieces)
            {
                if (!piece.Stands)
                    continue;
                KwRect both = piece.Rect(false).Join(piece.Rect(true));
                all = all is KwRect had ? had.Join(both) : both;
                if (piece.Member.Extra > 0)
                    continue;
                core = core is KwRect held ? held.Join(both) : both;
                Rigid |= piece.Kind.Fit.Rest == KwDecorRest.Level;
            }
            Valid &= core != null;
            Bounds = all ?? new KwRect(0f, 0f, 0f, 0f);
            Core = core ?? new KwRect(0f, 0f, 0f, 0f);
            (Front, Back) = (Core.MaxZ, Core.MinZ);
        }
    }

    /// <summary>
    /// Where and how a scene stands (DECORATE.md, "Scenes"): the cell its middle is on, its front turned the way it really
    /// faces (the water, a path, the dry dock, or square to a building or a floor), mirrored or not; scene coordinates to
    /// the world. Plain arithmetic.
    /// </summary>
    public readonly struct KwSiteFrame
    {
        public KwSiteFrame(KwDecorGrid grid, int cell, Vector3 front, bool mirror)
        {
            (Cell, Mirror, Origin, Front) = (cell, mirror, grid.On(cell), front);
            Right = new Vector3(front.z, 0f, -front.x);
        }

        public int Cell { get; }
        public bool Mirror { get; }
        public Vector3 Origin { get; }

        /// <summary>Level unit vectors: its front, and its right seen from behind it.</summary>
        public Vector3 Front { get; }
        public Vector3 Right { get; }

        public float Yaw => KwDecorPose.Facing(Front);

        /// <summary>A point of the scene's frame in the world, at its middle's height.</summary>
        public Vector3 World(float x, float z) => Origin + Right * (Mirror ? -x : x) + Front * z;

        /// <summary>A piece's turn in the world: the scene's, plus its own (<see cref="KwSceneMember.Turned"/>).</summary>
        public float YawOf(KwSceneMember member) => Yaw + member.Turned(Mirror);

        /// <summary>A rectangle of the scene's frame on the ground.</summary>
        public KwDecorBox Box(KwRect rect) =>
            new KwDecorBox(World(rect.MidX, rect.MidZ), Right, (rect.MaxX - rect.MinX) / 2f, (rect.MaxZ - rect.MinZ) / 2f);
    }
}
