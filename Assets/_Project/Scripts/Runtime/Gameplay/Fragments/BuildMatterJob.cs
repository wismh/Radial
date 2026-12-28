using _Project.Simulation;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;

namespace _Project.Fragments
{
    /// <summary>
    /// Turns fragments into draw data: matrices for full cells (they share one cube) and one dynamic mesh for edge
    /// pieces. A torn fragment is one thing for the rules and two layers for the eye. Also makes ghosts: a pale copy
    /// that shoots into the hole the moment a fragment is torn off, so the player sees a reaction while the fragment
    /// itself is still gaining speed.
    /// </summary>
    [BurstCompile]
    internal struct BuildMatterJob : IJob
    {
        private const float GhostSeconds = 0.13f;
        private const float GhostAlpha = 0.55f;
        private const int MaxGhosts = 512;
        private const float LayerSpread = 0.13f;

        [ReadOnly] public NativeArray<Fragment>.ReadOnly Fragments;
        [ReadOnly] public NativeArray<FragmentTumble>.ReadOnly Tumbles;
        [ReadOnly] public NativeArray<OwnerTally>.ReadOnly Owners;
        [ReadOnly] public NativeArray<PieceVertex>.ReadOnly PieceVertices;
        [ReadOnly] public NativeArray<int>.ReadOnly PieceIndices;
        [ReadOnly] public NativeArray<EdgeRange>.ReadOnly Pieces;
        public NativeList<Matrix4x4> Cubes;

        /// <summary>Darkness, alpha, brightness, looseness of every cube.</summary>
        public NativeList<Vector4> CubeShades;
        public NativeList<Matrix4x4> Ghosts;
        public NativeList<Vector4> GhostShades;
        public NativeList<MatterVertex> EdgeVertices;
        public NativeList<int> EdgeIndices;
        public float2 Hole;

        /// <summary>Way of the falling fragments per unit of depth.</summary>
        public float2 Lean;
        public float3 DarkColor;
        public int Count;

        public void Execute()
        {
            Cubes.Clear();
            CubeShades.Clear();
            Ghosts.Clear();
            GhostShades.Clear();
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

                AddMatter(fragment, Tumbles[i]);

                if (fragment.State == FragmentState.Pulled && fragment.Age < GhostSeconds && Ghosts.Length < MaxGhosts)
                {
                    AddGhost(fragment);
                }
            }
        }

        private void AddMatter(in Fragment fragment, in FragmentTumble tumble)
        {
            const float depth = MatterVolume.Depth;
            MatterLook look = MatterLook.Of(fragment, tumble);

            if (fragment.State == FragmentState.Attached)
            {
                AddLayer(fragment, look, look.Front, new float3(fragment.Position, depth * 0.5f), depth, 1f, 0f);
                return;
            }

            float2 place = fragment.Position + Lean * math.max(tumble.Depth, 0f);
            float squeeze = fragment.Scale * depth;
            math.sincos(fragment.Variation * 57f, out float sin, out float cos);
            float2 apart = new float2(cos, sin) * (LayerSpread * tumble.Looseness * fragment.Scale);

            var front = new float3(place - apart, tumble.Depth + squeeze * 0.25f);
            var back = new float3(place + apart, tumble.Depth + squeeze * 0.75f);
            AddLayer(fragment, look, look.Front, front, depth * 0.5f, 1f, tumble.Looseness);
            AddLayer(fragment, look, look.Back, back, depth * 0.5f, 0f, tumble.Looseness);
        }

        /// <param name="bulge">1 for the layer that carries the front of a dome.</param>
        private void AddLayer(
            in Fragment fragment, in MatterLook look, in float3x3 basis, float3 position, float thickness, float bulge,
            float looseness)
        {
            if (fragment.Mesh == Fragment.FullCell)
            {
                Cubes.Add(ToMatrix(basis, position, new float3(fragment.Size, thickness)));
                CubeShades.Add(new Vector4(look.Darkness, 1f, look.Brightness, looseness));
            }
            else
            {
                AddEdge(look, basis, position, thickness, bulge, Pieces[fragment.Mesh]);
            }
        }

        private void AddGhost(in Fragment fragment)
        {
            float t = fragment.Age / GhostSeconds;
            float scale = math.lerp(0.75f, 0.4f, t);
            float2 position = math.lerp(fragment.CapturedAt, Hole, t * t * (3f - 2f * t));
            var basis = new float3x3(quaternion.RotateZ(fragment.Rotation));
            var size = new float3(fragment.Size, fragment.Size.x) * scale;
            Ghosts.Add(ToMatrix(basis, new float3(position, 0f), size));
            GhostShades.Add(new Vector4(0f, GhostAlpha * (1f - t), 1f, 0f));
        }

        private static Matrix4x4 ToMatrix(in float3x3 basis, float3 position, float3 size) => new float4x4(
            new float4(basis.c0 * size.x, 0f),
            new float4(basis.c1 * size.y, 0f),
            new float4(basis.c2 * size.z, 0f),
            new float4(position, 1f));

        private void AddEdge(
            in MatterLook look, in float3x3 basis, float3 position, float thickness, float bulge, in EdgeRange piece)
        {
            float3 color = math.lerp(new float3(look.Brightness), DarkColor, look.Darkness);
            var color32 = new Color32((byte)(color.x * 255f), (byte)(color.y * 255f), (byte)(color.z * 255f), 255);
            int first = EdgeVertices.Length;

            for (int i = 0; i < piece.VertexCount; i++)
            {
                PieceVertex source = PieceVertices[piece.FirstVertex + i];
                float3 local = source.Position;
                local.z = local.z * thickness - source.Bulge * bulge;
                EdgeVertices.Add(new MatterVertex
                {
                    Position = position + math.mul(basis, local),
                    Normal = math.normalizesafe(math.mul(basis, source.Normal)),
                    Color = color32,
                });
            }

            for (int i = 0; i < piece.IndexCount; i++)
            {
                EdgeIndices.Add(first + PieceIndices[piece.FirstIndex + i]);
            }
        }
    }
}
