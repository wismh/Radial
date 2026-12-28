using System;
using System.Collections.Generic;
using _Project.Content;
using Unity.Collections;
using Unity.Mathematics;

namespace _Project.Fragments
{
    /// <summary>Edge pieces of all shapes packed for jobs. Pieces are addressed by one index over all shapes.</summary>
    public sealed class EdgeMeshLibrary : IDisposable
    {
        private readonly Dictionary<SlicedShape, int> _offsets = new();
        private NativeList<float2> _vertices = new(4096, Allocator.Persistent);
        private NativeList<int> _indices = new(8192, Allocator.Persistent);
        private NativeList<EdgeRange> _ranges = new(1024, Allocator.Persistent);

        public EdgeMeshLibrary(ShapeCatalog catalog)
        {
            foreach (SlicedShape shape in catalog.Shapes)
            {
                _offsets.Add(shape, _ranges.Length);

                foreach (EdgePiece piece in shape.Edges)
                {
                    Append(piece);
                }
            }
        }

        public NativeArray<float2>.ReadOnly Vertices => _vertices.AsArray().AsReadOnly();

        public NativeArray<int>.ReadOnly Indices => _indices.AsArray().AsReadOnly();

        public NativeArray<EdgeRange>.ReadOnly Ranges => _ranges.AsArray().AsReadOnly();

        public int OffsetOf(SlicedShape shape) => _offsets[shape];

        public void Dispose()
        {
            _vertices.Dispose();
            _indices.Dispose();
            _ranges.Dispose();
        }

        private void Append(EdgePiece piece)
        {
            _ranges.Add(new EdgeRange
            {
                FirstVertex = _vertices.Length,
                VertexCount = piece.Vertices.Length,
                FirstIndex = _indices.Length,
                IndexCount = piece.Triangles.Length,
            });

            foreach (UnityEngine.Vector2 vertex in piece.Vertices)
            {
                _vertices.Add(vertex);
            }

            foreach (int index in piece.Triangles)
            {
                _indices.Add(index);
            }
        }
    }
}
