using _Project.Simulation;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;

namespace _Project.Fragments
{
    /// <summary>
    /// Turns fragments into draw data: matrices for full cells (they share one quad) and one dynamic mesh for edge
    /// pieces. Also makes ghosts: a pale copy that shoots into the hole the moment a fragment is torn off, so the
    /// player sees a reaction while the fragment itself is still gaining speed.
    /// </summary>
    [BurstCompile]
    internal struct BuildFragmentVisualsJob : IJob
    {
        private const float GhostSeconds = 0.13f;
        private const float GhostAlpha = 0.55f;
        private const int MaxGhosts = 512;

        [ReadOnly] public NativeArray<Fragment>.ReadOnly Fragments;
        [ReadOnly] public NativeArray<OwnerTally>.ReadOnly Owners;
        [ReadOnly] public NativeArray<float2>.ReadOnly PieceVertices;
        [ReadOnly] public NativeArray<int>.ReadOnly PieceIndices;
        [ReadOnly] public NativeArray<EdgeRange>.ReadOnly Pieces;
        public NativeList<Matrix4x4> Quads;
        public NativeList<Matrix4x4> Ghosts;
        public NativeList<EdgeVertex> EdgeVertices;
        public NativeList<int> EdgeIndices;
        public float2 Hole;
        public float3 DarkColor;
        public int Count;

        public void Execute()
        {
            Quads.Clear();
            Ghosts.Clear();
            EdgeVertices.Clear();
            EdgeIndices.Clear();

            for (int i = 0; i < Count; i++)
            {
                Fragment fragment = Fragments[i];

                // An untouched obstacle draws itself as one whole mesh.
                if (fragment.State == FragmentState.None || !Owners[fragment.Owner].IsTouched)
                {
                    continue;
                }

                FragmentLook look = FragmentLook.Of(fragment);

                if (fragment.Mesh == Fragment.FullCell)
                {
                    Quads.Add(ToMatrix(look, fragment.Size));
                }
                else
                {
                    AddEdge(look, Pieces[fragment.Mesh]);
                }

                bool hasGhost = fragment.State == FragmentState.Pulled && fragment.Age < GhostSeconds;

                if (hasGhost && Ghosts.Length < MaxGhosts)
                {
                    Ghosts.Add(ToMatrix(GhostOf(fragment), fragment.Size));
                }
            }
        }

        private readonly FragmentLook GhostOf(in Fragment fragment)
        {
            float t = fragment.Age / GhostSeconds;
            float scale = math.lerp(0.75f, 0.4f, t);
            math.sincos(fragment.Rotation, out float sin, out float cos);
            return new FragmentLook
            {
                Position = math.lerp(fragment.CapturedAt, Hole, t * t * (3f - 2f * t)),
                Basis = new float2x2(cos, -sin, sin, cos) * scale,
                Alpha = GhostAlpha * (1f - t),
                Brightness = 1f,
            };
        }

        /// <summary>The third column is free in a flat world, the shader reads the shade from it.</summary>
        private static Matrix4x4 ToMatrix(in FragmentLook look, float2 size)
        {
            float2 x = look.Basis.c0 * size.x;
            float2 y = look.Basis.c1 * size.y;
            return new Matrix4x4(
                new Vector4(x.x, x.y, 0f, 0f),
                new Vector4(y.x, y.y, 0f, 0f),
                new Vector4(look.Darkness, look.Alpha, look.Brightness, 0f),
                new Vector4(look.Position.x, look.Position.y, 0f, 1f));
        }

        private void AddEdge(in FragmentLook look, in EdgeRange piece)
        {
            float3 color = math.lerp(new float3(look.Brightness), DarkColor, look.Darkness);
            var color32 = new Color32(
                (byte)(color.x * 255f), (byte)(color.y * 255f), (byte)(color.z * 255f), (byte)(look.Alpha * 255f));
            int first = EdgeVertices.Length;

            for (int i = 0; i < piece.VertexCount; i++)
            {
                float2 position = look.Position + math.mul(look.Basis, PieceVertices[piece.FirstVertex + i]);
                EdgeVertices.Add(new EdgeVertex { Position = new float3(position, 0f), Color = color32 });
            }

            for (int i = 0; i < piece.IndexCount; i++)
            {
                EdgeIndices.Add(first + PieceIndices[piece.FirstIndex + i]);
            }
        }
    }
}
