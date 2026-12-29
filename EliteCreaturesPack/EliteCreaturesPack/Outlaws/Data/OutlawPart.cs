using UnityEngine;

namespace EliteCreaturesPack.Outlaws.Data
{
    /// <summary>A mesh of our own: what an outlaw wears over the paint (weighted to his bones), or what he holds.</summary>
    public sealed class OutlawPart
    {
        public string Name = "";
        public Vector3[] Points = null!, Normals = null!;
        public Vector2[] Uv = null!;
        public BoneWeight[] Weights = null!;
        public int[][] Triangles = null!;

        /// <summary>For something held: the bone it hangs on and where in that bone's frame.</summary>
        public string Bone = "";
        public Vector3 At;
        public Quaternion Turn = Quaternion.identity;

        /// <summary>The bow only: its points fully drawn, in the order of <see cref="Points"/>.</summary>
        public Vector3[]? Drawn;

        /// <summary>The mesh, skinned when bind poses are given.</summary>
        public Mesh Build(Matrix4x4[]? bind)
        {
            var mesh = new Mesh { name = "ecp_outlaw_" + Name, vertices = Points, normals = Normals, uv = Uv, subMeshCount = Triangles.Length };
            for (int i = 0; i < Triangles.Length; i++)
            {
                mesh.SetTriangles(Triangles[i], i);
            }
            if (bind != null)
            {
                mesh.boneWeights = Weights;
                mesh.bindposes = bind;
            }
            mesh.RecalculateTangents();
            mesh.RecalculateBounds();
            return mesh;
        }
    }
}
