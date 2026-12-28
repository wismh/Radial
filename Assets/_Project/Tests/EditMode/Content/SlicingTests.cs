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
        public void Slice_EveryRecipe_FragmentsFillTheWholeShape(ShapeRecipe recipe)
        {
            SliceResult slice = Slice(recipe);
            float expected = PolygonClipper.Area(recipe.Outline);
            float fragments = slice.Fragments.Sum(fragment => fragment.Mesh == Fragment.FullCell
                ? fragment.Size.x * fragment.Size.y
                : FrontArea(slice.Edges[fragment.Mesh]));

            Assert.That(slice.Area, Is.EqualTo(expected).Within(expected * 1e-3f));
            Assert.That(fragments, Is.EqualTo(expected).Within(expected * 0.01f), "less than 1 % may be lost as dust");
        }

        /// <summary>The volume of a closed body does not depend on the point it is measured from.</summary>
        [TestCaseSource(nameof(Recipes))]
        public void Slice_EveryRecipe_PiecesAreClosed(ShapeRecipe recipe)
        {
            foreach (EdgePiece piece in Slice(recipe).Edges)
            {
                float volume = Volume(piece, Vector3.zero);
                Assert.That(volume, Is.Positive);
                Assert.That(Volume(piece, new Vector3(3f, -5f, 7f)), Is.EqualTo(volume).Within(1e-3f));
            }
        }

        [TestCaseSource(nameof(Recipes))]
        public void Slice_EveryRecipe_FacesLookWhereTheirNormalsDo(ShapeRecipe recipe)
        {
            foreach (EdgePiece piece in Slice(recipe).Edges)
            {
                AssertFacing(piece.Vertices, piece.Normals, piece.Triangles);
            }

            Mesh whole = Whole(recipe);
            AssertFacing(whole.vertices, whole.normals, whole.triangles);
            Object.DestroyImmediate(whole);
        }

        /// <summary>Otherwise the player sees a flash at the first bite.</summary>
        [TestCaseSource(nameof(Recipes))]
        public void Slice_EveryRecipe_FragmentsHaveTheFrontOfTheWholeModel(ShapeRecipe recipe)
        {
            SliceResult slice = Slice(recipe);
            Mesh whole = Whole(recipe);
            Vector3[] places = whole.vertices;
            Vector3[] normals = whole.normals;

            foreach (FragmentSeed fragment in slice.Fragments.Where(fragment => fragment.Mesh != Fragment.FullCell))
            {
                EdgePiece piece = slice.Edges[fragment.Mesh];

                for (int i = 0; i < piece.Vertices.Length; i++)
                {
                    if (piece.Normals[i].z >= 0f)
                    {
                        continue;
                    }

                    Vector3 place = piece.Vertices[i] + (Vector3)fragment.LocalPosition;
                    place.z = -piece.Bulges[i];
                    bool found = Enumerable.Range(0, places.Length).Any(j =>
                        (places[j] - place).sqrMagnitude < 1e-5f && Vector3.Dot(normals[j], piece.Normals[i]) > 0.999f);
                    Assert.That(found, Is.True, $"{recipe.Id}: {place}");
                }
            }

            Object.DestroyImmediate(whole);
        }

        [TestCaseSource(nameof(Recipes))]
        public void Slice_EveryRecipe_FullCellsShareOneMeshAndColliderFitsBox2D(ShapeRecipe recipe)
        {
            int full = Slice(recipe).Fragments.Count(fragment => fragment.Mesh == Fragment.FullCell);
            Assert.That(full > 0, Is.EqualTo(recipe.Dome.IsFlat), "cells of a dome all differ");
            Assert.That(recipe.CircleRadius > 0f || recipe.Parts.All(part => part.Length <= 8), Is.True);
            Assert.That(recipe.Parts.All(part => PolygonClipper.Area(part) > 0f), Is.True, "parts are counter-clockwise");
        }

        [Test]
        public void Slice_Tile_IsFiveByFiveWithFourRoundedCorners()
        {
            SliceResult slice = Slice(ShapeRecipeBook.All.First(recipe => recipe.Id == "tile"));
            Assert.That(slice.Fragments, Has.Length.EqualTo(25));
            Assert.That(slice.Edges, Has.Length.EqualTo(4));
        }

        private static SliceResult Slice(ShapeRecipe recipe) =>
            MeshSlicer.Slice(recipe.Outline, EarClipper.Triangulate(recipe.Outline), recipe.Dome);

        private static Mesh Whole(ShapeRecipe recipe)
        {
            var mesh = new Mesh();
            Slice(recipe).Whole.Fill(mesh, MatterVolume.Depth);
            return mesh;
        }

        private static void AssertFacing(Vector3[] vertices, Vector3[] normals, int[] triangles)
        {
            for (int i = 0; i < triangles.Length; i += 3)
            {
                (int a, int b, int c) = (triangles[i], triangles[i + 1], triangles[i + 2]);
                Vector3 facing = Vector3.Cross(vertices[b] - vertices[a], vertices[c] - vertices[a]);

                // Slivers have no reliable direction and nobody sees them.
                if (facing.magnitude > 1e-4f)
                {
                    Assert.That(Vector3.Dot(facing.normalized, normals[a]), Is.GreaterThan(0.5f));
                }
            }
        }

        private static float FrontArea(EdgePiece piece)
        {
            float area = 0f;

            for (int i = 0; i < piece.Triangles.Length; i += 3)
            {
                int first = piece.Triangles[i];

                if (piece.Normals[first].z < 0f)
                {
                    area += Mathf.Abs(PolygonClipper.Area(new Vector2[]
                    {
                        piece.Vertices[first],
                        piece.Vertices[piece.Triangles[i + 1]],
                        piece.Vertices[piece.Triangles[i + 2]],
                    }));
                }
            }

            return area;
        }

        private static float Volume(EdgePiece piece, Vector3 origin)
        {
            float volume = 0f;

            for (int i = 0; i < piece.Triangles.Length; i += 3)
            {
                Vector3 a = piece.Vertices[piece.Triangles[i]] - origin;
                Vector3 b = piece.Vertices[piece.Triangles[i + 1]] - origin;
                Vector3 c = piece.Vertices[piece.Triangles[i + 2]] - origin;
                volume += Vector3.Dot(a, Vector3.Cross(b, c)) / 6f;
            }

            return volume;
        }
    }
}
