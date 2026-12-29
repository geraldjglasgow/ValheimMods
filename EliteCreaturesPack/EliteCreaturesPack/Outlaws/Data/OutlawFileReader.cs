using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEngine;

namespace EliteCreaturesPack.Outlaws.Data
{
    /// <summary>Reads an outlaw's file in the order the workshop wrote it.</summary>
    internal sealed class OutlawFileReader
    {
        private const string Version = "OUTLAW3";
        private readonly BinaryReader r;
        private readonly OutlawFile file = new OutlawFile();

        public OutlawFileReader(BinaryReader reader) => r = reader;

        public OutlawFile Read()
        {
            if (Text() != Version)
            {
                throw new InvalidDataException("an outlaw's file is of another version than the code");
            }
            file.Size = F();
            ReadBones();
            ReadShape();
            file.Tint = new Color(F(), F(), F());
            file.Hair = new Color(F(), F(), F());
            file.Beard = r.ReadInt32();
            Times(() => file.Worn.Add(ReadPart()));
            Times(() => file.Held.Add(ReadHeld()));
            Times(() =>
            {
                OutlawMove move = ReadMove();
                file.Moves[move.Name] = move;
            });
            return file;
        }

        private void ReadBones()
        {
            int n = r.ReadInt32();
            (file.Bones, file.Up, file.At, file.Turn) = (new string[n], new int[n], new Vector3[n], new Quaternion[n]);
            for (int i = 0; i < n; i++)
            {
                (file.Bones[i], file.Up[i], file.At[i], file.Turn[i]) = (Text(), r.ReadInt32(), V(), new Quaternion(F(), F(), F(), F()));
            }
        }

        private void ReadShape()
        {
            file.Shape = Many(file.Bones.Length * 16, F);
            file.Floor = F();
            Times(() =>
            {
                var bump = new List<float>(Many(6, F));
                bump.AddRange(Many(r.ReadInt32(), F));
                file.Bumps.Add(bump.ToArray());
            });
        }

        private OutlawPart ReadPart()
        {
            var part = new OutlawPart { Name = Text() };
            int n = r.ReadInt32();
            part.Points = Many(n, V);
            part.Normals = Many(n, V);
            part.Uv = Many(n, () => new Vector2(F(), F()));
            int[] bone = Many(n * 4, r.ReadInt32);
            float[] weight = Many(n * 4, F);
            part.Weights = new BoneWeight[n];
            for (int i = 0; i < n; i++)
            {
                part.Weights[i] = Weight(bone, weight, i * 4);
            }
            part.Triangles = Many(r.ReadInt32(), () => Many(r.ReadInt32(), r.ReadInt32));
            return part;
        }

        private static BoneWeight Weight(int[] bone, float[] weight, int i) => new BoneWeight
        {
            boneIndex0 = bone[i], boneIndex1 = bone[i + 1], boneIndex2 = bone[i + 2], boneIndex3 = bone[i + 3],
            weight0 = weight[i], weight1 = weight[i + 1], weight2 = weight[i + 2], weight3 = weight[i + 3],
        };

        private OutlawPart ReadHeld()
        {
            (string bone, Vector3 at, Quaternion turn) = (Text(), V(), new Quaternion(F(), F(), F(), F()));
            OutlawPart part = ReadPart();
            (part.Bone, part.At, part.Turn) = (bone, at, turn);
            if (part.Name == "bow")
            {
                part.Drawn = Many(part.Points.Length, V);
            }
            return part;
        }

        private OutlawMove ReadMove()
        {
            var move = new OutlawMove { Name = Text(), Loop = r.ReadInt32() != 0, Frames = r.ReadInt32(), Hit = F(), Speed = F() };
            (move.Hips, move.Draw, move.Turns) = (new Vector3[move.Frames], new float[move.Frames], new Quaternion[move.Frames][]);
            for (int f = 0; f < move.Frames; f++)
            {
                (move.Hips[f], move.Draw[f]) = (V(), F());
                move.Turns[f] = Many(file.Bones.Length, () => new Quaternion(S(), S(), S(), S()).normalized);
            }
            return move;
        }

        private void Times(Action read)
        {
            for (int n = r.ReadInt32(); n > 0; n--)
            {
                read();
            }
        }

        private float F() => r.ReadSingle();
        private float S() => r.ReadInt16() / 32767f;
        private Vector3 V() => new Vector3(F(), F(), F());
        private string Text() => Encoding.UTF8.GetString(r.ReadBytes(r.ReadInt32()));

        private static T[] Many<T>(int n, Func<T> one)
        {
            var all = new T[n];
            for (int i = 0; i < n; i++)
            {
                all[i] = one();
            }
            return all;
        }
    }
}
