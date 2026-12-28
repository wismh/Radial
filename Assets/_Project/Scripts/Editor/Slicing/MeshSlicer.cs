using System.Collections.Generic;
using System.Linq;
using _Project.Content;
using _Project.Simulation;
using UnityEngine;

namespace _Project.Editor.Slicing
{
    /// <summary>
    /// Cuts a flat mesh into a grid of thick fragments. Cells that are fully covered carry no mesh of their own: the
    /// game draws all of them with one shared cube. Cells cut by the outline or lying under a dome keep their exact
    /// geometry, equal ones share it.
    /// </summary>
    public static class MeshSlicer
    {
        public const float TargetCell = 0.26f;

        private const float FullShare = 0.999f;
        private const float DustShare = 0.01f;
        private const float Tolerance = 1e-4f;

        public static SliceResult Slice(IReadOnlyList<Vector2> vertices, IReadOnlyList<int> triangles, Dome dome)
        {
            Vector2 min = vertices.Aggregate(Vector2.Min);
            Vector2 size = vertices.Aggregate(Vector2.Max) - min;
            var grid = new Vector2Int(
                Mathf.Max(1, Mathf.RoundToInt(size.x / TargetCell)),
                Mathf.Max(1, Mathf.RoundToInt(size.y / TargetCell)));
            var cell = new Vector2(size.x / grid.x, size.y / grid.y);

            var border = new ShapeBorder(vertices, triangles);
            var whole = new VolumeBuilder(dome);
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

                    // The untouched model is made of the very faces the fragments have.
                    pieces.ForEach(whole.AddFront);

                    if (share < DustShare)
                    {
                        continue;
                    }

                    var index = new Vector2Int(x, y);
                    fragments.Add(share >= FullShare && dome.IsFlat
                        ? new FragmentSeed { LocalPosition = rect.center, Size = cell, Mesh = -1, Cell = index }
                        : CreateEdge(pieces, rect, index, border, dome, edges));
                }
            }

            foreach (ShapeBorder.Segment segment in border.Segments)
            {
                whole.AddWall(
                    segment.A,
                    segment.B,
                    dome.TiltWall(segment.NormalAt(segment.A), MatterVolume.Depth),
                    dome.TiltWall(segment.NormalAt(segment.B), MatterVolume.Depth));
            }

            return new SliceResult
            {
                Grid = grid,
                CellSize = cell,
                Origin = min,
                Area = totalArea,
                Whole = whole,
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
            List<List<Vector2>> pieces, Rect rect, Vector2Int cell, ShapeBorder border, Dome dome, List<EdgePiece> edges)
        {
            Vector2 min = pieces.SelectMany(piece => piece).Aggregate(Vector2.Min);
            Vector2 max = pieces.SelectMany(piece => piece).Aggregate(Vector2.Max);
            Vector2 center = (min + max) * 0.5f;
            var volume = new VolumeBuilder(dome);

            foreach (List<Vector2> piece in pieces)
            {
                volume.AddFront(piece);
                volume.AddBack(piece);
            }

            foreach ((Vector2 a, Vector2 b) in OpenEdges(pieces))
            {
                if (IsCut(a, b, rect))
                {
                    Vector2 cut = ShapeBorder.Outwards(a, b);
                    volume.AddWall(a, b, cut, cut);
                    continue;
                }

                (Vector2 A, Vector2 B) normals = border.NormalsOf(a, b);
                volume.AddWall(
                    a,
                    b,
                    dome.TiltWall(normals.A, MatterVolume.Depth),
                    dome.TiltWall(normals.B, MatterVolume.Depth));
            }

            return new FragmentSeed
            {
                LocalPosition = center,
                Size = max - min,
                Mesh = FindOrAdd(edges, volume.ToPiece(center)),
                Cell = cell,
            };
        }

        /// <summary>Edges that no two pieces share: the outline of the cell.</summary>
        private static List<(Vector2 A, Vector2 B)> OpenEdges(List<List<Vector2>> pieces)
        {
            var open = new List<(Vector2 A, Vector2 B)>();

            foreach (List<Vector2> piece in pieces)
            {
                for (int i = 0; i < piece.Count; i++)
                {
                    Vector2 a = piece[i];
                    Vector2 b = piece[(i + 1) % piece.Count];

                    if (IsNear(a, b))
                    {
                        continue;
                    }

                    int twin = open.FindIndex(edge => IsNear(edge.A, b) && IsNear(edge.B, a));

                    if (twin >= 0)
                    {
                        open.RemoveAt(twin);
                    }
                    else
                    {
                        open.Add((a, b));
                    }
                }
            }

            return open;
        }

        private static bool IsNear(Vector2 a, Vector2 b) => (a - b).sqrMagnitude < Tolerance * Tolerance;

        /// <summary>True when the edge was made by the knife and not by the outline.</summary>
        private static bool IsCut(Vector2 a, Vector2 b, Rect rect) =>
            BothAt(a.x, b.x, rect.xMin) || BothAt(a.x, b.x, rect.xMax)
            || BothAt(a.y, b.y, rect.yMin) || BothAt(a.y, b.y, rect.yMax);

        private static bool BothAt(float a, float b, float side) =>
            Mathf.Abs(a - side) < Tolerance && Mathf.Abs(b - side) < Tolerance;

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
                && IsSame(a.Vertices, b.Vertices)
                && IsSame(a.Normals, b.Normals)
                && a.Bulges.Zip(b.Bulges, (left, right) => Mathf.Abs(left - right)).All(gap => gap < 1e-3f);
        }

        private static bool IsSame(Vector3[] a, Vector3[] b) =>
            a.Zip(b, (left, right) => (left - right).sqrMagnitude).All(gap => gap < 1e-6f);
    }
}
