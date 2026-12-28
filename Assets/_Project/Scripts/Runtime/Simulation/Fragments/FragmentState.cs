namespace _Project.Simulation
{
    public enum FragmentState : byte
    {
        /// <summary>Free place in the buffer.</summary>
        None,

        /// <summary>Part of its obstacle.</summary>
        Attached,

        /// <summary>Torn off, flies on its own. Still deadly for the balloon.</summary>
        Pulled,

        /// <summary>Crossed the rim of the hole: harmless, disappears in a moment.</summary>
        Committed,

        /// <summary>Reached the core in this step.</summary>
        Absorbed,

        /// <summary>Left behind below the screen in this step.</summary>
        Lost,
    }
}
