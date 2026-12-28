using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;

namespace _Project.Simulation
{
    /// <summary>Collects results of the move: counts per obstacle, hits on the balloon; frees finished fragments.</summary>
    [BurstCompile]
    internal struct TallyFragmentsJob : IJob
    {
        public NativeArray<Fragment> Fragments;
        public NativeArray<OwnerTally> Owners;
        public NativeReference<StepResult> Result;
        public BalloonShape Balloon;
        public int Count;

        public void Execute()
        {
            var result = new StepResult { ThreatDistance = float.MaxValue };

            for (int i = 0; i < Owners.Length; i++)
            {
                OwnerTally owner = Owners[i];
                owner.Bitten = false;
                Owners[i] = owner;
            }

            for (int i = 0; i < Count; i++)
            {
                Fragment fragment = Fragments[i];

                if (fragment.State == FragmentState.None)
                {
                    continue;
                }

                if (fragment.IsDangerous)
                {
                    Threaten(ref result, fragment);
                }

                bool finished = fragment.State is FragmentState.Absorbed or FragmentState.Lost;

                if (finished || fragment.JustCaptured)
                {
                    Settle(ref result, fragment);
                }

                if (finished)
                {
                    Fragments[i] = default;
                }
            }

            result.BalloonHit = result.ThreatDistance <= 0f;
            Result.Value = result;
        }

        private void Threaten(ref StepResult result, in Fragment fragment)
        {
            float radius = math.cmin(fragment.Size) * 0.5f;
            float distance = Balloon.Distance(fragment.Position, radius);

            if (distance < result.ThreatDistance)
            {
                result.ThreatDistance = distance;
                result.ThreatPosition = fragment.Position;
            }
        }

        private void Settle(ref StepResult result, in Fragment fragment)
        {
            OwnerTally owner = Owners[fragment.Owner];

            if (fragment.JustCaptured)
            {
                owner.Attached--;
                owner.Bitten = true;
                result.Captured++;
            }

            if (fragment.State == FragmentState.Absorbed)
            {
                owner.Alive--;
                owner.Absorbed++;
                owner.LastAbsorbedAt = fragment.Position;
                result.Absorbed++;
            }
            else if (fragment.State == FragmentState.Lost)
            {
                owner.Alive--;
            }

            Owners[fragment.Owner] = owner;
        }
    }
}
