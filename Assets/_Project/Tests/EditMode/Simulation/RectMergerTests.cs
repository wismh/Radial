using System.Collections.Generic;
using System.Linq;
using _Project.Simulation;
using NUnit.Framework;
using UnityEngine;

namespace _Project.Tests
{
    public sealed class RectMergerTests
    {
        [Test]
        public void Merge_FullGrid_IsOneRectangle()
        {
            Assert.That(Merge(Enumerable.Repeat(true, 20).ToArray(), new Vector2Int(5, 4)), Has.Count.EqualTo(1));
        }

        [Test]
        public void Merge_EmptyGrid_IsNothing()
        {
            Assert.That(Merge(new bool[20], new Vector2Int(5, 4)), Is.Empty);
        }

        [Test]
        public void Merge_RandomGrids_CoverEveryCellExactlyOnce()
        {
            var random = new System.Random(3);
            var grid = new Vector2Int(9, 7);

            for (int i = 0; i < 200; i++)
            {
                bool[] cells = Enumerable.Range(0, grid.x * grid.y).Select(_ => random.Next(3) > 0).ToArray();
                var covered = new int[cells.Length];

                foreach (RectInt rect in Merge((bool[])cells.Clone(), grid))
                {
                    foreach (Vector2Int cell in rect.allPositionsWithin)
                    {
                        covered[cell.y * grid.x + cell.x]++;
                    }
                }

                Assert.That(covered, Is.EqualTo(cells.Select(filled => filled ? 1 : 0)));
            }
        }

        private static List<RectInt> Merge(bool[] cells, Vector2Int grid)
        {
            var rects = new List<RectInt>();
            RectMerger.Merge(cells, grid, rects);
            return rects;
        }
    }
}
