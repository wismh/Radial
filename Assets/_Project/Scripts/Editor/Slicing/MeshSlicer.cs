using System.Collections.Generic;
using System.Linq;
using _Project.Content;
using _Project.Simulation;
using UnityEngine;

namespace _Project.Editor.Slicing
{
    /// <summary>
    /// Cuts a flat mesh into a grid of fragments. Cells that are fully covered carry no mesh of their own: the game
    /// draws all of them with one shared quad. Cells cut by the outline keep their exact geometry, equal ones share it.
    /// </summary>
    public static class MeshSlicer
    {
        public const float TargetCell = 0.26f;

        private const float FullShare = 0.999f;
        private const float DustShare = 0.01f;

        public static SliceResult Slice(IReadOnlyList<Vector2> vertices, IReadOnlyList<int> triangles)
        {
            Vector2 min = vertices.Aggregate(Vector2.Min);
            Vector2 size = vertices.Aggregate(Vector2.Max) - min;
            var grid = new Vector2Int(
                Mathf.Max(1, Mathf.RoundToInt(size.x / TargetCell)),
                Mathf.Max(1, Mathf.RoundToInt(size.y / TargetCell)));
            var cell = new Vector2(size.x / grid.x, size.y / grid.y);

            var fragments = new List<FragmentSeed>();
            var edges = new List<EdgePiece>();
            float totalArea = 0f;

            for (int y = 0; y < grid.y; y++)
            {
                for (int x = 0; x < grid.x; x++)
                {
                    var rect = new Rect(min.x + x * cell.x, min.y + y * cell.y, cell.x, cell.y);
                    List<List<Vector2>> pieces = CutCell(vertices, triangles, rect);
                    float share = pieces.Sum(PolygonClipper.Area) / (cell.x * cell.y);
                    totalArea += share * cell.x * cell.y;

                    if (share < DustShare)
                    {
                        continue;
                    }

                    var index = new Vector2Int(x, y);
                    fragments.Add(share >= FullShare
                        ? new FragmentSeed { LocalPosition = rect.center, Size = cell, Mesh = -1, Cell = index }
                        : CreateEdge(pieces, index, edges));
                }
            }

            return new SliceResult
            {
                Grid = grid,
                CellSize = cell,
                Origin = min,
                Area = totalArea,
                Fragments = fragments.ToArray(),
                Edges = edges.ToArray(),
            };
        }

        private static List<List<Vector2>> CutCell(
            IReadOnlyList<Vector2> vertices, IReadOnlyList<int> triangles, Rect rect)
        {
            var pieces = new List<List<Vector2>>();

            for (int i = 0; i < triangles.Count; i += 3)
            {
                Vector2 a = vertices[triangles[i]];
                Vector2 b = vertices[triangles[i + 1]];
                Vector2 c = vertices[triangles[i + 2]];
                Vector2[] triangle = PolygonClipper.Area(new[] { a, b, c }) >= 0f ? new[] { a, b, c } : new[] { a, c, b };
                List<Vector2> piece = PolygonClipper.Clip(triangle, rect);

                if (piece.Count >= 3)
                {
                    pieces.Add(piece);
                }
            }

            return pieces;
        }

        private static FragmentSeed CreateEdge(
            List<List<Vector2>> pieces, Vector2Int cell, List<EdgePiece> edges)
        {
            Vector2 min = pieces.SelectMany(piece => piece).Aggregate(Vector2.Min);
            Vector2 max = pieces.SelectMany(piece => piece).Aggregate(Vector2.Max);
            Vector2 center = (min + max) * 0.5f;
            var vertices = new List<Vector2>();
            var triangles = new List<int>();

            foreach (List<Vector2> piece in pieces)
            {
                int first = vertices.Count;
                vertices.AddRange(piece.Select(point => point - center));

                for (int i = 2; i < piece.Count; i++)
                {
                    triangles.Add(first);
                    triangles.Add(first + i);
                    triangles.Add(first + i - 1);
                }
            }

            var edge = new EdgePiece { Vertices = vertices.ToArray(), Triangles = triangles.ToArray() };
            return new FragmentSeed
            {
                LocalPosition = center,
                Size = max - min,
                Mesh = FindOrAdd(edges, edge),
                Cell = cell,
            };
        }

        private static int FindOrAdd(List<EdgePiece> edges, EdgePiece edge)
        {
            int same = edges.FindIndex(other => IsSame(other, edge));

            if (same >= 0)
            {
                return same;
            }

            edges.Add(edge);
            return edges.Count - 1;
        }

        private static bool IsSame(EdgePiece a, EdgePiece b)
        {
            return a.Vertices.Length == b.Vertices.Length
                && a.Triangles.SequenceEqual(b.Triangles)
                && a.Vertices.Zip(b.Vertices, (left, right) => (left - right).sqrMagnitude).All(gap => gap < 1e-6f);
        }
    }
}
