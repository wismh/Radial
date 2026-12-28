namespace _Project.Simulation
{
    /// <summary>
    /// The third dimension of the world. Rules live in the plane z = 0: everything has its front face there and goes
    /// away from the player, so the outline the player sees is the outline the rules use.
    /// </summary>
    public static class MatterVolume
    {
        /// <summary>Two cells deep: a torn fragment is drawn as two cubes.</summary>
        public const float Depth = 0.52f;
    }
}
