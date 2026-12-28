using System.Collections.Generic;
using System.Linq;
using _Project.Content;
using _Project.Editor.Slicing;
using _Project.Simulation;
using NUnit.Framework;
using UnityEngine;

namespace _Project.Tests
{
    public sealed class SlicingTests
    {
        private static IEnumerable<ShapeRecipe> Recipes => ShapeRecipeBook.All;

        [Test]
        public void Clip_PolygonOverTwoCells_KeepsTheArea()
        {
            Vector2[] triangle = { new(0.2f, 0.1f), new(1.8f, 0.4f), new(0.9f, 0.9f) };
            float left = PolygonClipper.Area(PolygonClipper.Clip(triangle, new Rect(0f, 0f, 1f, 1f)));
            float right = PolygonClipper.Area(PolygonClipper.Clip(triangle, new Rect(1f, 0f, 1f, 1f)));
            Assert.That(left + right, Is.EqualTo(PolygonClipper.Area(triangle)).Within(1e-5f));
        }

        [Test]
        public void Clip_PolygonOutside_IsEmpty()
        {
            Vector2[] triangle = { new(5f, 5f), new(6f, 5f), new(5f, 6f) };
            Assert.That(PolygonClipper.Clip(triangle, new Rect(0f, 0f, 1f, 1f)), Is.Empty);
        }

        [TestCaseSource(nameof(Recipes))]
        public void Slice_EveryRecipe_FragmentsCoverTheWholeShape(ShapeRecipe recipe)
        {
            SliceResult slice = MeshSlicer.Slice(recipe.Outline, EarClipper.Triangulate(recipe.Outline));
            float expected = PolygonClipper.Area(recipe.Outline);
            float fragments = slice.Fragments.Sum(fragment => Area(slice, fragment));

            Assert.That(slice.Area, Is.EqualTo(expected).Within(expected * 1e-3f));
            Assert.That(fragments, Is.EqualTo(expected).Within(expected * 0.01f), "less than 1 % may be lost as dust");
        }

        [TestCaseSource(nameof(Recipes))]
        public void Slice_EveryRecipe_FullCellsShareOneMeshAndColliderFitsBox2D(ShapeRecipe recipe)
        {
            SliceResult slice = MeshSlicer.Slice(recipe.Outline, EarClipper.Triangulate(recipe.Outline));
            int full = slice.Fragments.Count(fragment => fragment.Mesh == Fragment.FullCell);
            Assert.That(full, Is.Positive);
            Assert.That(recipe.CircleRadius > 0f || recipe.Parts.All(part => part.Length <= 8), Is.True);
            Assert.That(recipe.Parts.All(part => PolygonClipper.Area(part) > 0f), Is.True, "parts are counter-clockwise");
        }

        [Test]
        public void Slice_Tile_IsFiveByFiveWithFourRoundedCorners()
        {
            ShapeRecipe tile = ShapeRecipeBook.All.First(recipe => recipe.Id == "tile");
            SliceResult slice = MeshSlicer.Slice(tile.Outline, EarClipper.Triangulate(tile.Outline));
            Assert.That(slice.Fragments, Has.Length.EqualTo(25));
            Assert.That(slice.Edges, Has.Length.EqualTo(4));
        }

        private static float Area(SliceResult slice, FragmentSeed fragment)
        {
            if (fragment.Mesh == Fragment.FullCell)
            {
                return fragment.Size.x * fragment.Size.y;
            }

            EdgePiece edge = slice.Edges[fragment.Mesh];
            float area = 0f;

            for (int i = 0; i < edge.Triangles.Length; i += 3)
            {
                area += Mathf.Abs(PolygonClipper.Area(new[]
                {
                    edge.Vertices[edge.Triangles[i]],
                    edge.Vertices[edge.Triangles[i + 1]],
                    edge.Vertices[edge.Triangles[i + 2]],
                }));
            }

            return area;
        }
    }
}
