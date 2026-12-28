using Newtonsoft.Json;
using UnityEngine.Scripting;

namespace _Project.Content
{
    [Preserve]
    internal sealed class TemplateDto
    {
        [JsonProperty(Required = Required.Always)] public string Id;
        [JsonProperty(Required = Required.Always)] public Levels.Difficulty[] Steps;
    }
}
