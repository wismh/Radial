using System;
using System.Collections.Generic;

namespace _Project.Simulation
{
    /// <summary>Hands out continuous ranges of a fixed buffer, first fit, and glues freed neighbours together.</summary>
    public sealed class FragmentRangeAllocator
    {
        private readonly List<(int Start, int Length)> _free = new();
        private readonly int _capacity;

        public FragmentRangeAllocator(int capacity)
        {
            _capacity = capacity;
            Clear();
        }

        public void Clear()
        {
            _free.Clear();
            _free.Add((0, _capacity));
        }

        public bool TryTake(int length, out int start)
        {
            for (int i = 0; i < _free.Count; i++)
            {
                (int freeStart, int freeLength) = _free[i];

                if (freeLength < length)
                {
                    continue;
                }

                start = freeStart;

                if (freeLength == length)
                {
                    _free.RemoveAt(i);
                }
                else
                {
                    _free[i] = (freeStart + length, freeLength - length);
                }

                return true;
            }

            start = -1;
            return false;
        }

        public void Return(int start, int length)
        {
            int index = 0;

            while (index < _free.Count && _free[index].Start < start)
            {
                index++;
            }

            bool overlapsNext = index < _free.Count && start + length > _free[index].Start;
            bool overlapsPrevious = index > 0 && _free[index - 1].Start + _free[index - 1].Length > start;

            if (overlapsNext || overlapsPrevious)
            {
                throw new InvalidOperationException($"Range {start}..{start + length} is already free.");
            }

            _free.Insert(index, (start, length));
            MergeWithNext(index);

            if (index > 0)
            {
                MergeWithNext(index - 1);
            }
        }

        private void MergeWithNext(int index)
        {
            if (index + 1 >= _free.Count)
            {
                return;
            }

            (int start, int length) = _free[index];
            (int nextStart, int nextLength) = _free[index + 1];

            if (start + length == nextStart)
            {
                _free[index] = (start, length + nextLength);
                _free.RemoveAt(index + 1);
            }
        }
    }
}
