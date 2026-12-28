namespace _Project.Levels
{
    /// <summary>White destructible body inside a block.</summary>
    public sealed class ObstacleDefinition
    {
        public ObstacleDefinition(
            string shapeId,
            Point2 position,
            float rotation = 0f,
            BodyKind body = BodyKind.Kinematic,
            float gravity = 0f,
            MotionDefinition motion = null,
            ActivationDefinition activation = null)
        {
            ShapeId = shapeId;
            Position = position;
            Rotation = rotation;
            Body = body;
            Gravity = gravity;
            Motion = motion ?? MotionDefinition.None;
            Activation = activation ?? ActivationDefinition.OnEnterScreen;
        }

        public string ShapeId { get; }

        public Point2 Position { get; }

        /// <summary>Degrees, counter-clockwise.</summary>
        public float Rotation { get; }

        public BodyKind Body { get; }

        /// <summary>Multiplier of the world gravity for dynamic bodies; 0 floats in place until pushed.</summary>
        public float Gravity { get; }

        public MotionDefinition Motion { get; }

        public ActivationDefinition Activation { get; }
    }
}
