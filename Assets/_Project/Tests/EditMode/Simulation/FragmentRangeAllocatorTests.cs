using System;
using System.Collections.Generic;
using _Project.Simulation;
using NUnit.Framework;

namespace _Project.Tests
{
    public sealed class FragmentRangeAllocatorTests
    {
        [Test]
        public void TakeAndReturn_RandomOrder_RangesNeverOverlapAndNothingLeaks()
        {
            const int capacity = 500;
            var allocator = new FragmentRangeAllocator(capacity);
            var taken = new List<(int Start, int Length)>();
            var used = new bool[capacity];
            var random = new Random(1);

            for (int i = 0; i < 3000; i++)
            {
                int length = random.Next(1, 60);

                if (random.Next(2) == 0 && allocator.TryTake(length, out int start))
                {
                    Mark(used, start, length, true);
                    taken.Add((start, length));
                }
                else if (taken.Count > 0)
                {
                    int index = random.Next(taken.Count);
                    Mark(used, taken[index].Start, taken[index].Length, false);
                    allocator.Return(taken[index].Start, taken[index].Length);
                    taken.RemoveAt(index);
                }
            }

            foreach ((int start, int length) in taken)
            {
                allocator.Return(start, length);
            }

            Assert.That(allocator.TryTake(capacity, out _), Is.True, "the buffer must be whole again");
        }

        [Test]
        public void Return_SameRangeTwice_Throws()
        {
            var allocator = new FragmentRangeAllocator(10);
            allocator.TryTake(4, out int start);
            allocator.Return(start, 4);
            Assert.Throws<InvalidOperationException>(() => allocator.Return(start, 4));
        }

        private static void Mark(bool[] used, int start, int length, bool value)
        {
            for (int i = start; i < start + length; i++)
            {
                Assert.That(used[i], Is.EqualTo(!value));
                used[i] = value;
            }
        }
    }
}
