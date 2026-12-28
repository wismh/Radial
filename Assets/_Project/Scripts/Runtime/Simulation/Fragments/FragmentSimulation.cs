using System;
using System.Collections.Generic;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;

namespace _Project.Simulation
{
    /// <summary>
    /// All fragments of the world in one preallocated buffer. An obstacle owns a continuous range of it from the
    /// moment it appears until its last fragment is gone. Knows nothing about score, sound or levels.
    /// </summary>
    public sealed class FragmentSimulation : IDisposable
    {
        private const int BatchSize = 128;

        private readonly FragmentRangeAllocator _ranges;
        private readonly Stack<int> _freeOwners = new();
        private readonly (int Start, int Length)[] _ownerRanges;

        private NativeArray<Fragment> _fragments;
        private NativeArray<BodyPose> _bodies;
        private NativeArray<OwnerTally> _owners;
        private NativeReference<StepResult> _result;
        private int _spawned;

        public FragmentSimulation(int capacity, int maxOwners)
        {
            _ranges = new FragmentRangeAllocator(capacity);
            _ownerRanges = new (int, int)[maxOwners];
            _fragments = new NativeArray<Fragment>(capacity, Allocator.Persistent);
            _bodies = new NativeArray<BodyPose>(maxOwners, Allocator.Persistent);
            _owners = new NativeArray<OwnerTally>(maxOwners, Allocator.Persistent);
            _result = new NativeReference<StepResult>(Allocator.Persistent);
            Clear();
        }

        /// <summary>The whole buffer, free places included.</summary>
        public NativeArray<Fragment>.ReadOnly Fragments => _fragments.AsReadOnly();

        public NativeArray<OwnerTally>.ReadOnly Owners => _owners.AsReadOnly();

        /// <summary>Every used fragment has an index below this one.</summary>
        public int UsedLength { get; private set; }

        public bool TrySpawn(IReadOnlyList<FragmentSeed> seeds, int meshOffset, in BodyPose pose, out int owner)
        {
            owner = -1;

            if (_freeOwners.Count == 0 || !_ranges.TryTake(seeds.Count, out int start))
            {
                return false;
            }

            owner = _freeOwners.Pop();
            _ownerRanges[owner] = (start, seeds.Count);
            _bodies[owner] = pose;
            _owners[owner] = new OwnerTally { Total = seeds.Count, Attached = seeds.Count, Alive = seeds.Count };

            for (int i = 0; i < seeds.Count; i++)
            {
                FragmentSeed seed = seeds[i];
                _fragments[start + i] = new Fragment
                {
                    State = FragmentState.Attached,
                    LocalPosition = seed.LocalPosition,
                    Position = pose.TransformPoint(seed.LocalPosition),
                    Rotation = pose.Rotation,
                    Size = seed.Size,
                    Scale = 1f,
                    Owner = owner,
                    Mesh = seed.Mesh < 0 ? Fragment.FullCell : seed.Mesh + meshOffset,
                    Variation = math.frac((_spawned + i) * 0.6180339f),
                };
            }

            _spawned = (_spawned + seeds.Count) % 100000;
            UsedLength = Math.Max(UsedLength, start + seeds.Count);
            return true;
        }

        public void SetPose(int owner, in BodyPose pose) => _bodies[owner] = pose;

        public OwnerTally Tally(int owner) => _owners[owner];

        /// <param name="index">Index of the seed the fragment was spawned from.</param>
        public bool IsAttached(int owner, int index) =>
            _fragments[_ownerRanges[owner].Start + index].State == FragmentState.Attached;

        public void Despawn(int owner)
        {
            (int start, int length) = _ownerRanges[owner];

            for (int i = 0; i < length; i++)
            {
                _fragments[start + i] = default;
            }

            _ranges.Return(start, length);
            _owners[owner] = default;
            _freeOwners.Push(owner);
        }

        public void Clear()
        {
            _ranges.Clear();
            _freeOwners.Clear();

            for (int i = _owners.Length - 1; i >= 0; i--)
            {
                _freeOwners.Push(i);
                _owners[i] = default;
            }

            for (int i = 0; i < _fragments.Length; i++)
            {
                _fragments[i] = default;
            }

            UsedLength = 0;
        }

        public StepResult Step(
            in StepInput input, in FragmentSettings settings, NativeArray<WallSegment>.ReadOnly walls)
        {
            JobHandle move = new MoveFragmentsJob
            {
                Fragments = _fragments,
                Bodies = _bodies,
                Walls = walls,
                Hole = input.Hole,
                Settings = settings,
                LostBelow = input.LostBelow,
                DeltaTime = input.DeltaTime,
            }.Schedule(UsedLength, BatchSize);

            new TallyFragmentsJob
            {
                Fragments = _fragments,
                Owners = _owners,
                Result = _result,
                Balloon = input.Balloon,
                Count = UsedLength,
            }.Schedule(move).Complete();

            return _result.Value;
        }

        public void Dispose()
        {
            _fragments.Dispose();
            _bodies.Dispose();
            _owners.Dispose();
            _result.Dispose();
        }
    }
}
