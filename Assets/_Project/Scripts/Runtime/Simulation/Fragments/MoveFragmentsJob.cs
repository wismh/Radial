using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;

namespace _Project.Simulation
{
    /// <summary>Moves every fragment and changes its state. Fragments do not see each other, so it runs in parallel.</summary>
    [BurstCompile]
    internal struct MoveFragmentsJob : IJobParallelFor
    {
        public NativeArray<Fragment> Fragments;
        [ReadOnly] public NativeArray<BodyPose> Bodies;
        [ReadOnly] public NativeArray<WallSegment>.ReadOnly Walls;
        public HoleField Hole;
        public FragmentSettings Settings;
        public float LostBelow;
        public float DeltaTime;

        public void Execute(int index)
        {
            Fragment fragment = Fragments[index];
            bool isFree = fragment.State == FragmentState.None;

            if (isFree)
            {
                return;
            }

            BodyPose body = Bodies[fragment.Owner];
            FragmentMotion.Step(ref fragment, body, Hole, Settings, Walls, LostBelow, DeltaTime);
            Fragments[index] = fragment;
        }
    }
}
