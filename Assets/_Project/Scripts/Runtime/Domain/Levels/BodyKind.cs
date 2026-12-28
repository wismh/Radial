namespace _Project.Levels
{
    public enum BodyKind
    {
        /// <summary>Holds its place or follows its motion; pushes others, is never pushed.</summary>
        Kinematic,

        /// <summary>A free body: collides, spins and can be pushed.</summary>
        Dynamic,
    }
}
