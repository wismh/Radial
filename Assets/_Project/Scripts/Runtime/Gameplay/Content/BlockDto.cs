using Newtonsoft.Json;
using UnityEngine.Scripting;

namespace _Project.Content
{
    /// <summary>Block as it is written in JSON. Optional parts are null when the file does not mention them.</summary>
    [Preserve]
    [JsonObject(ItemRequired = Required.DisallowNull)]
    internal sealed class BlockDto
    {
        [JsonProperty(Required = Required.Always)] public string Id;
        [JsonProperty(Required = Required.Always)] public Levels.Difficulty Difficulty;
        [JsonProperty(Required = Required.Always)] public float Height;
        public WallDto[] Walls = { };
        [JsonProperty(Required = Required.Always)] public ObstacleDto[] Obstacles;
    }
}
