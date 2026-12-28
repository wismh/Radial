namespace _Project.Levels
{
    /// <summary>
    /// Small xorshift generator. System.Random and UnityEngine.Random do not promise the same sequence on every
    /// platform and version, and a level must be the same everywhere.
    /// </summary>
    public sealed class SeededRandom
    {
        private uint _state;

        public SeededRandom(int seed)
        {
            // Neighbouring seeds (level numbers) must not give similar sequences: mix the bits first.
            uint mixed = unchecked((uint)seed + 0x9E3779B9u);
            mixed = unchecked((mixed ^ (mixed >> 16)) * 0x85EBCA6Bu);
            mixed = unchecked((mixed ^ (mixed >> 13)) * 0xC2B2AE35u);
            mixed ^= mixed >> 16;
            _state = mixed == 0u ? 1u : mixed;
        }

        /// <summary>Integer in [0, exclusiveMax).</summary>
        public int Next(int exclusiveMax)
        {
            _state ^= _state << 13;
            _state ^= _state >> 17;
            _state ^= _state << 5;
            return (int)(_state % (uint)exclusiveMax);
        }
    }
}
