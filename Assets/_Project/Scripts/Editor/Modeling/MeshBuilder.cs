using System.Collections.Generic;
using UnityEngine;

namespace _Project.Editor.Modeling
{
    /// <summary>Collects vertex-coloured quads into one mesh.</summary>
    public sealed class MeshBuilder
    {
        private readonly List<Vector3> _vertices = new();
        private readonly List<Vector3> _normals = new();
        private readonly List<Color32> _colors = new();
        private readonly List<int> _triangles = new();

        /// <summary>Applied to everything that is added next.</summary>
        public Matrix4x4 Place { get; set; } = Matrix4x4.identity;

        /// <summary>Corners go around the quad; the side with the normals is the visible one.</summary>
        public void AddQuad(Vector3[] corners, Vector3[] normals, Color32 color)
        {
            // The project works in linear space and Unity converts colours of materials, but not of vertices.
            Color32 linear = ((Color)color).linear;
            int first = _vertices.Count;
            Matrix4x4 normalPlace = Place.inverse.transpose;

            for (int i = 0; i < 4; i++)
            {
                _vertices.Add(Place.MultiplyPoint3x4(corners[i]));
                _normals.Add(normalPlace.MultiplyVector(normals[i]).normalized);
                _colors.Add(linear);
            }

            Vector3 facing = Vector3.Cross(corners[2] - corners[0], corners[3] - corners[1]);
            bool isClockwise = Vector3.Dot(facing, normals[0] + normals[1] + normals[2] + normals[3]) > 0f;
            _triangles.AddRange(isClockwise
                ? new[] { first, first + 1, first + 2, first, first + 2, first + 3 }
                : new[] { first, first + 2, first + 1, first, first + 3, first + 2 });
        }

        public void AddBox(Vector3 center, Vector3 size, Color32 color)
        {
            foreach (Vector3 normal in new[]
            {
                Vector3.left, Vector3.right, Vector3.up, Vector3.down, Vector3.forward, Vector3.back,
            })
            {
                Vector3 up = normal.y != 0f ? Vector3.forward : Vector3.up;
                Vector3 right = Vector3.Cross(normal, up);
                var corners = new[] { normal - right - up, normal - right + up, normal + right + up, normal + right - up };

                for (int i = 0; i < 4; i++)
                {
                    corners[i] = center + Vector3.Scale(corners[i], size * 0.5f);
                }

                AddQuad(corners, new[] { normal, normal, normal, normal }, color);
            }
        }

        public void Fill(Mesh mesh)
        {
            mesh.Clear();
            mesh.SetVertices(_vertices);
            mesh.SetNormals(_normals);
            mesh.SetColors(_colors);
            mesh.SetTriangles(_triangles, 0);
            mesh.RecalculateBounds();
        }
    }
}
