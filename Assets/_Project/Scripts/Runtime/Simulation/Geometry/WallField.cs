using System;
using System.Collections.Generic;
using Unity.Collections;

namespace _Project.Simulation
{
    /// <summary>Walls that are in the world now, packed for jobs.</summary>
    public sealed class WallField : IDisposable
    {
        private readonly List<(int Block, WallSegment Wall)> _entries = new();
        private NativeList<WallSegment> _walls = new(64, Allocator.Persistent);

        public NativeArray<WallSegment>.ReadOnly Walls => _walls.AsArray().AsReadOnly();

        public void Add(int block, WallSegment wall)
        {
            _entries.Add((block, wall));
            _walls.Add(wall);
        }

        public void RemoveBlock(int block)
        {
            _entries.RemoveAll(entry => entry.Block == block);
            _walls.Clear();

            foreach ((int _, WallSegment wall) in _entries)
            {
                _walls.Add(wall);
            }
        }

        public void Clear()
        {
            _entries.Clear();
            _walls.Clear();
        }

        public void Dispose() => _walls.Dispose();
    }
}
