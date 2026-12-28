using System;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;

namespace _Project.Simulation
{
    /// <summary>Third dimension of all fragments, index by index with <see cref="FragmentSimulation"/>.</summary>
    public sealed class FragmentTumbler : IDisposable
    {
        private const int BatchSize = 128;

        private readonly FragmentSimulation _fragments;
        private NativeArray<FragmentTumble> _tumbles;

        public FragmentTumbler(FragmentSimulation fragments)
        {
            _fragments = fragments;
            _tumbles = new NativeArray<FragmentTumble>(fragments.Fragments.Length, Allocator.Persistent);
        }

        public NativeArray<FragmentTumble>.ReadOnly Tumbles => _tumbles.AsReadOnly();

        /// <summary>Once per drawn frame: the rules do not wait for it.</summary>
        public void Step(float2 hole, float discRadius, float dt)
        {
            new TumbleFragmentsJob
            {
                Fragments = _fragments.Fragments,
                Tumbles = _tumbles,
                Hole = hole,
                DiscRadius = discRadius,
                DeltaTime = dt,
            }.Schedule(_fragments.UsedLength, BatchSize).Complete();
        }

        public void Dispose() => _tumbles.Dispose();
    }
}
