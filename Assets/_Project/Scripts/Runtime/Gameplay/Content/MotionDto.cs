using Newtonsoft.Json;
using UnityEngine.Scripting;

namespace _Project.Content
{
    [Preserve]
    internal sealed class MotionDto
    {
        [JsonProperty(Required = Required.Always)] public Levels.MotionType Type;
        [JsonProperty(Required = Required.Always)] public float Amplitude;
        [JsonProperty(Required = Required.Always)] public float Period;
    }
}
