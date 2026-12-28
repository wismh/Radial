using Newtonsoft.Json;
using UnityEngine.Scripting;

namespace _Project.Content
{
    [Preserve]
    internal sealed class ObstacleDto
    {
        [JsonProperty(Required = Required.Always)] public string Shape;
        [JsonProperty(Required = Required.Always)] public float[] Pos;
        public float Rot;
        public Levels.BodyKind Body;
        public float Gravity;
        public MotionDto Motion;
        public ActivationDto Activate;
        public RepeatDto Repeat;
    }
}
