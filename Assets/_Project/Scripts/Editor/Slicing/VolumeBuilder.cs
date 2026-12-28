using System.Collections.Generic;
using System.Linq;
using _Project.Content;
using UnityEngine;

namespace _Project.Editor.Slicing
{
    /// <summary>Gives thickness to flat polygons: front, back and side walls. z goes from -0.5 to 0.5.</summary>
    public sealed class VolumeBuilder
    {
        private const float Front = -0.5f;
        private const float Back = 0.5f;

        private readonly Dome _dome;
        private readonly List<Vector3> _vertices = new();
        private readonly List<Vector3> _normals = new();
        private readonly List<float> _bulges = new();
        private readonly List<int> _triangles = new();

        public VolumeBuilder(Dome dome) => _dome = dome;

        /// <param name="polygon">Convex, counter-clockwise.</param>
        public void AddFront(IReadOnlyList<Vector2> polygon) => AddFan(polygon.Select(FrontPoint).ToArray());

        public void AddBack(IReadOnlyList<Vector2> polygon) =>
            AddFan(polygon.Reverse().Select(point => (At(_dome.ToBack(point), Back), Vector3.forward, 0f)).ToArray());

        /// <summary>Side wall over an edge of a counter-clockwise polygon.</summary>
        public void AddWall(Vector2 a, Vector2 b, Vector3 normalA, Vector3 normalB) => AddFan(new[]
        {
            (At(b, Front), normalB, _dome.BulgeAt(b)),
            (At(a, Front), normalA, _dome.BulgeAt(a)),
            (At(_dome.ToBack(a), Back), normalA, 0f),
            (At(_dome.ToBack(b), Back), normalB, 0f),
        });

        /// <summary>Piece for the dynamic mesh.</summary>
        public EdgePiece ToPiece(Vector2 center) => new()
        {
            Vertices = _vertices.Select(vertex => vertex - (Vector3)center).ToArray(),
            Normals = _normals.ToArray(),
            Bulges = _bulges.ToArray(),
            Triangles = _triangles.ToArray(),
        };

        /// <summary>Real mesh with the front in the plane z = 0.</summary>
        public void Fill(Mesh mesh, float depth)
        {
            mesh.Clear();
            mesh.vertices = _vertices
                .Select((vertex, i) => new Vector3(vertex.x, vertex.y, (vertex.z - Front) * depth - _bulges[i]))
                .ToArray();
            mesh.normals = _normals.ToArray();
            mesh.colors32 = Enumerable.Repeat(new Color32(255, 255, 255, 255), _vertices.Count).ToArray();
            mesh.triangles = _triangles.ToArray();
            mesh.RecalculateBounds();
        }

        private static Vector3 At(Vector2 point, float z) => new(point.x, point.y, z);

        private (Vector3, Vector3, float) FrontPoint(Vector2 point) =>
            (At(point, Front), _dome.NormalAt(point), _dome.BulgeAt(point));

        /// <summary>Corners go counter-clockwise for the one who looks at the face, Unity wants the opposite.</summary>
        private void AddFan(IReadOnlyList<(Vector3 Position, Vector3 Normal, float Bulge)> corners)
        {
            int first = _vertices.Count;

            foreach ((Vector3 position, Vector3 normal, float bulge) in corners)
            {
                _vertices.Add(position);
                _normals.Add(normal);
                _bulges.Add(bulge);
            }

            for (int i = 2; i < corners.Count; i++)
            {
                _triangles.Add(first);
                _triangles.Add(first + i);
                _triangles.Add(first + i - 1);
            }
        }
    }
}
