using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;

namespace _Project.Simulation
{
    [BurstCompile]
    internal struct TumbleFragmentsJob : IJobParallelFor
    {
        [ReadOnly] public NativeArray<Fragment>.ReadOnly Fragments;
        public NativeArray<FragmentTumble> Tumbles;
        public float2 Hole;
        public float DiscRadius;
        public float DeltaTime;

        public void Execute(int index)
        {
            FragmentTumble tumble = Tumbles[index];
            TumbleMotion.Step(ref tumble, Fragments[index], Hole, DiscRadius, DeltaTime);
            Tumbles[index] = tumble;
        }
    }
}
