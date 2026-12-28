using Unity.Mathematics;

namespace _Project.Simulation
{
    /// <summary>What is left of an obstacle.</summary>
    public struct OwnerTally
    {
        public int Total;
        public int Attached;

        /// <summary>Attached and flying together.</summary>
        public int Alive;
        public int Absorbed;
        public float2 LastAbsorbedAt;

        /// <summary>Some of the attached fragments were torn off in the last step.</summary>
        public bool Bitten;

        public readonly bool IsTouched => Attached < Total;

        /// <summary>Every fragment ended in the hole, none was left behind.</summary>
        public readonly bool IsFullyAbsorbed => Total > 0 && Absorbed == Total;
    }
}
