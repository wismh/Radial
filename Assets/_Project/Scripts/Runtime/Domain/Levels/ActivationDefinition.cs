namespace _Project.Levels
{
    /// <summary>
    /// When an obstacle starts to move (kinematic) or is released (dynamic). Value is a distance for
    /// <see cref="ActivationType.DistanceToBalloon"/> and seconds on screen for <see cref="ActivationType.Delay"/>.
    /// </summary>
    public sealed class ActivationDefinition
    {
        public static readonly ActivationDefinition OnEnterScreen = new(ActivationType.OnEnterScreen, 0f);

        public ActivationDefinition(ActivationType type, float value)
        {
            Type = type;
            Value = value;
        }

        public ActivationType Type { get; }

        public float Value { get; }

        public bool IsMet(float secondsOnScreen, float distanceToBalloon, bool touched)
        {
            return Type switch
            {
                ActivationType.OnEnterScreen => true,
                ActivationType.Delay => secondsOnScreen >= Value,
                ActivationType.DistanceToBalloon => distanceToBalloon <= Value,
                ActivationType.OnTouched => touched,
                _ => false,
            };
        }
    }
}
