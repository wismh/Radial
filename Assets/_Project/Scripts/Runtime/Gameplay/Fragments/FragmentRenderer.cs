using System;
using _Project.Simulation;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Rendering;

namespace _Project.Fragments
{
    /// <summary>Draws all torn matter with a handful of draw calls, however many fragments there are.</summary>
    public sealed class FragmentRenderer : IDisposable
    {
        /// <summary>Limit of one Graphics.RenderMeshInstanced call.</summary>
        private const int BatchSize = 1023;

        private const MeshUpdateFlags NoChecks = MeshUpdateFlags.DontValidateIndices
            | MeshUpdateFlags.DontRecalculateBounds
            | MeshUpdateFlags.DontNotifyMeshUsers;

        private static readonly int DarkColorId = Shader.PropertyToID("_DarkColor");
        private static readonly int ShadeId = Shader.PropertyToID("_Shade");

        private readonly FragmentSimulation _fragments;
        private readonly FragmentTumbler _tumbler;
        private readonly EdgeMeshLibrary _edges;
        private readonly FragmentMaterials _materials;
        private readonly float3 _darkColor;
        private readonly Mesh _cube;
        private readonly Mesh _edgeMesh;
        private readonly MaterialPropertyBlock _properties = new();
        private readonly Vector4[] _shades = new Vector4[BatchSize];

        private NativeList<Matrix4x4> _cubes;
        private NativeList<Vector4> _cubeShades;
        private NativeList<Matrix4x4> _ghosts;
        private NativeList<Vector4> _ghostShades;
        private NativeList<MatterVertex> _edgeVertices;
        private NativeList<int> _edgeIndices;
        private int _vertexCapacity;
        private int _indexCapacity;

        public FragmentRenderer(
            FragmentSimulation fragments,
            FragmentTumbler tumbler,
            EdgeMeshLibrary edges,
            FragmentMaterials materials)
        {
            _fragments = fragments;
            _tumbler = tumbler;
            _edges = edges;
            _materials = materials;
            Color dark = materials.Matter.GetColor(DarkColorId).linear;
            _darkColor = new float3(dark.r, dark.g, dark.b);
            _cube = CubeMesh.Create();
            _edgeMesh = new Mesh { name = "Edge fragments", hideFlags = HideFlags.DontSave };
            _edgeMesh.MarkDynamic();

            int capacity = fragments.Fragments.Length;
            _cubes = new NativeList<Matrix4x4>(capacity, Allocator.Persistent);
            _cubeShades = new NativeList<Vector4>(capacity, Allocator.Persistent);
            _ghosts = new NativeList<Matrix4x4>(512, Allocator.Persistent);
            _ghostShades = new NativeList<Vector4>(512, Allocator.Persistent);
            _edgeVertices = new NativeList<MatterVertex>(capacity * 4, Allocator.Persistent);
            _edgeIndices = new NativeList<int>(capacity * 8, Allocator.Persistent);
            ResizeEdgeMesh();
        }

        /// <summary>Cubes drawn in the last frame.</summary>
        public int DrawnCubes => _cubes.Length;

        /// <summary>Vertices of edge pieces built in the last frame: the most expensive part of the picture.</summary>
        public int DrawnEdgeVertices => _edgeVertices.Length;

        /// <param name="lean">Way of the falling fragments per unit of depth, the funnel leans the same.</param>
        public void Render(float2 hole, float2 lean, float2 viewCenter)
        {
            new BuildMatterJob
            {
                Fragments = _fragments.Fragments,
                Tumbles = _tumbler.Tumbles,
                Owners = _fragments.Owners,
                PieceVertices = _edges.Vertices,
                PieceIndices = _edges.Indices,
                Pieces = _edges.Ranges,
                Cubes = _cubes,
                CubeShades = _cubeShades,
                Ghosts = _ghosts,
                GhostShades = _ghostShades,
                EdgeVertices = _edgeVertices,
                EdgeIndices = _edgeIndices,
                Hole = hole,
                Lean = lean,
                DarkColor = _darkColor,
                Count = _fragments.UsedLength,
            }.Run();

            var bounds = new Bounds(new Vector3(viewCenter.x, viewCenter.y, 0f), new Vector3(60f, 60f, 8f));
            DrawInstances(_cubes, _cubeShades, _materials.Matter, bounds);
            DrawEdges(bounds);
            DrawInstances(_ghosts, _ghostShades, _materials.Ghost, bounds);
        }

        public void Dispose()
        {
            _cubes.Dispose();
            _cubeShades.Dispose();
            _ghosts.Dispose();
            _ghostShades.Dispose();
            _edgeVertices.Dispose();
            _edgeIndices.Dispose();
            UnityEngine.Object.Destroy(_cube);
            UnityEngine.Object.Destroy(_edgeMesh);
        }

        private void DrawInstances(
            NativeList<Matrix4x4> instances, NativeList<Vector4> shades, Material material, Bounds bounds)
        {
            var parameters = new RenderParams(material) { worldBounds = bounds, matProps = _properties };

            for (int start = 0; start < instances.Length; start += BatchSize)
            {
                int count = Mathf.Min(BatchSize, instances.Length - start);
                NativeArray<Vector4>.Copy(shades.AsArray(), start, _shades, 0, count);
                _properties.SetVectorArray(ShadeId, _shades);
                Graphics.RenderMeshInstanced(parameters, _cube, 0, instances.AsArray(), count, start);
            }
        }

        private void DrawEdges(Bounds bounds)
        {
            if (_edgeIndices.Length == 0)
            {
                return;
            }

            // The lists grow by themselves when a level has unusually many edge pieces.
            if (_edgeVertices.Length > _vertexCapacity || _edgeIndices.Length > _indexCapacity)
            {
                ResizeEdgeMesh();
            }

            _edgeMesh.SetVertexBufferData(_edgeVertices.AsArray(), 0, 0, _edgeVertices.Length, 0, NoChecks);
            _edgeMesh.SetIndexBufferData(_edgeIndices.AsArray(), 0, 0, _edgeIndices.Length, NoChecks);
            _edgeMesh.subMeshCount = 1;
            _edgeMesh.SetSubMesh(0, new SubMeshDescriptor(0, _edgeIndices.Length), NoChecks);
            Graphics.RenderMesh(new RenderParams(_materials.Edges) { worldBounds = bounds }, _edgeMesh, 0, Matrix4x4.identity);
        }

        private void ResizeEdgeMesh()
        {
            _vertexCapacity = _edgeVertices.Capacity;
            _indexCapacity = _edgeIndices.Capacity;
            _edgeMesh.SetVertexBufferParams(
                _vertexCapacity,
                new VertexAttributeDescriptor(VertexAttribute.Position, VertexAttributeFormat.Float32, 3),
                new VertexAttributeDescriptor(VertexAttribute.Normal, VertexAttributeFormat.Float32, 3),
                new VertexAttributeDescriptor(VertexAttribute.Color, VertexAttributeFormat.UNorm8, 4));
            _edgeMesh.SetIndexBufferParams(_indexCapacity, IndexFormat.UInt32);
        }
    }
}
