using Newtonsoft.Json;
using UnityEngine.Scripting;

namespace _Project.Content
{
    [Preserve]
    internal sealed class CampaignDto
    {
        [JsonProperty(Required = Required.Always)] public string[][] Levels;
    }
}
