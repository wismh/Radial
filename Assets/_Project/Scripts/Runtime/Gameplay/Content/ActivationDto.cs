using Newtonsoft.Json;
using UnityEngine.Scripting;

namespace _Project.Content
{
    [Preserve]
    internal sealed class ActivationDto
    {
        [JsonProperty(Required = Required.Always)] public Levels.ActivationType When;
        public float Value;
    }
}
