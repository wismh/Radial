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

        private readonly FragmentSimulation _fragments;
        private readonly EdgeMeshLibrary _edges;
        private readonly FragmentMaterials _materials;
        private readonly float3 _darkColor;
        private readonly Mesh _quad;
        private readonly Mesh _edgeMesh;

        private NativeList<Matrix4x4> _quads;
        private NativeList<Matrix4x4> _ghosts;
        private NativeList<EdgeVertex> _edgeVertices;
        private NativeList<int> _edgeIndices;
        private int _vertexCapacity;
        private int _indexCapacity;

        public FragmentRenderer(FragmentSimulation fragments, EdgeMeshLibrary edges, FragmentMaterials materials)
        {
            _fragments = fragments;
            _edges = edges;
            _materials = materials;
            Color dark = materials.Matter.GetColor(DarkColorId);
            _darkColor = new float3(dark.r, dark.g, dark.b);
            _quad = CreateQuad();
            _edgeMesh = new Mesh { name = "Edge fragments", hideFlags = HideFlags.DontSave };
            _edgeMesh.MarkDynamic();

            int capacity = fragments.Fragments.Length;
            _quads = new NativeList<Matrix4x4>(capacity, Allocator.Persistent);
            _ghosts = new NativeList<Matrix4x4>(512, Allocator.Persistent);
            _edgeVertices = new NativeList<EdgeVertex>(capacity * 4, Allocator.Persistent);
            _edgeIndices = new NativeList<int>(capacity * 8, Allocator.Persistent);
            ResizeEdgeMesh();
        }

        /// <summary>Fragments drawn in the last frame.</summary>
        public int DrawnCount { get; private set; }

        public void Render(float2 hole, float2 viewCenter)
        {
            new BuildFragmentVisualsJob
            {
                Fragments = _fragments.Fragments,
                Owners = _fragments.Owners,
                PieceVertices = _edges.Vertices,
                PieceIndices = _edges.Indices,
                Pieces = _edges.Ranges,
                Quads = _quads,
                Ghosts = _ghosts,
                EdgeVertices = _edgeVertices,
                EdgeIndices = _edgeIndices,
                Hole = hole,
                DarkColor = _darkColor,
                Count = _fragments.UsedLength,
            }.Run();

            DrawnCount = _quads.Length + _ghosts.Length;
            var bounds = new Bounds(new Vector3(viewCenter.x, viewCenter.y, 0f), Vector3.one * 200f);
            DrawInstances(_ghosts, _materials.Ghost, bounds);
            DrawInstances(_quads, _materials.Matter, bounds);
            DrawEdges(bounds);
        }

        public void Dispose()
        {
            _quads.Dispose();
            _ghosts.Dispose();
            _edgeVertices.Dispose();
            _edgeIndices.Dispose();
            UnityEngine.Object.Destroy(_quad);
            UnityEngine.Object.Destroy(_edgeMesh);
        }

        private void DrawInstances(NativeList<Matrix4x4> instances, Material material, Bounds bounds)
        {
            var parameters = new RenderParams(material) { worldBounds = bounds };

            for (int start = 0; start < instances.Length; start += BatchSize)
            {
                int count = Mathf.Min(BatchSize, instances.Length - start);
                Graphics.RenderMeshInstanced(parameters, _quad, 0, instances.AsArray(), count, start);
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
                new VertexAttributeDescriptor(VertexAttribute.Color, VertexAttributeFormat.UNorm8, 4));
            _edgeMesh.SetIndexBufferParams(_indexCapacity, IndexFormat.UInt32);
        }

        private static Mesh CreateQuad()
        {
            var mesh = new Mesh
            {
                name = "Fragment",
                hideFlags = HideFlags.DontSave,
                vertices = new Vector3[] { new(-0.5f, -0.5f), new(-0.5f, 0.5f), new(0.5f, 0.5f), new(0.5f, -0.5f) },
                triangles = new[] { 0, 1, 2, 0, 2, 3 },
            };
            mesh.UploadMeshData(true);
            return mesh;
        }
    }
}
