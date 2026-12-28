using System.IO;
using System.Linq;
using _Project.Content;
using _Project.Simulation;
using UnityEditor;
using UnityEngine;

namespace _Project.Editor.Slicing
{
    /// <summary>Writes sliced shapes as assets. Existing assets are updated in place, so references survive.</summary>
    public static class ShapeBaker
    {
        public const string Folder = "Assets/_Project/Configurations/Shapes";
        public const string CatalogPath = Folder + "/" + nameof(ShapeCatalog) + ".asset";

        [MenuItem("Tools/Radial/Rebuild Shapes")]
        public static void RebuildAll()
        {
            Directory.CreateDirectory(Folder);

            foreach (ShapeRecipe recipe in ShapeRecipeBook.All)
            {
                ColliderPart[] parts = recipe.Parts.Select(points => new ColliderPart { Points = points }).ToArray();
                Bake(recipe.Id, recipe.Outline, EarClipper.Triangulate(recipe.Outline), recipe.Dome, recipe.CircleRadius, parts);
            }

            RebuildCatalog();
        }

        [MenuItem("Assets/Radial/Slice Mesh Into Shape")]
        private static void SliceSelected()
        {
            foreach (Mesh mesh in Selection.GetFiltered<Mesh>(SelectionMode.Assets))
            {
                Vector2[] vertices = mesh.vertices.Select(vertex => (Vector2)vertex).ToArray();
                Bake(mesh.name.ToLowerInvariant(), vertices, mesh.triangles, Dome.Flat, 0f, null);
            }

            RebuildCatalog();
        }

        [MenuItem("Assets/Radial/Slice Mesh Into Shape", true)]
        private static bool CanSliceSelected() => Selection.GetFiltered<Mesh>(SelectionMode.Assets).Length > 0;

        private static void Bake(
            string id, Vector2[] vertices, int[] triangles, Dome dome, float circleRadius, ColliderPart[] parts)
        {
            SliceResult slice = MeshSlicer.Slice(vertices, triangles, dome);
            string path = $"{Folder}/{id}.asset";
            var shape = AssetDatabase.LoadAssetAtPath<SlicedShape>(path);

            if (shape == null)
            {
                shape = ScriptableObject.CreateInstance<SlicedShape>();
                AssetDatabase.CreateAsset(shape, path);
            }

            Mesh whole = shape.Whole;

            if (whole == null)
            {
                whole = new Mesh();
                AssetDatabase.AddObjectToAsset(whole, shape);
            }

            whole.name = id;
            slice.Whole.Fill(whole, MatterVolume.Depth);
            shape.Fill(
                id, whole, slice.Grid, slice.CellSize, slice.Origin, slice.Area, circleRadius,
                parts ?? PartsFromCells(slice), slice.Fragments, slice.Edges);
            EditorUtility.SetDirty(shape);
        }

        private static ColliderPart[] PartsFromCells(SliceResult slice)
        {
            return ObstacleRects.FromSeeds(slice.Fragments, slice.Grid, _ => true)
                .Select(rect => new ColliderPart
                {
                    Points = ObstacleRects.ToCorners(rect, slice.Origin, slice.CellSize),
                })
                .ToArray();
        }

        private static void RebuildCatalog()
        {
            var catalog = AssetDatabase.LoadAssetAtPath<ShapeCatalog>(CatalogPath);

            if (catalog == null)
            {
                catalog = ScriptableObject.CreateInstance<ShapeCatalog>();
                AssetDatabase.CreateAsset(catalog, CatalogPath);
            }

            catalog.Fill(AssetDatabase.FindAssets($"t:{nameof(SlicedShape)}", new[] { Folder })
                .Select(AssetDatabase.GUIDToAssetPath)
                .Select(AssetDatabase.LoadAssetAtPath<SlicedShape>)
                .OrderBy(shape => shape.Id, System.StringComparer.Ordinal)
                .ToArray());
            EditorUtility.SetDirty(catalog);
            AssetDatabase.SaveAssets();
        }
    }
}
