using Newtonsoft.Json;
using UnityEngine.Scripting;

namespace _Project.Content
{
    [Preserve]
    internal sealed class WallDto
    {
        [JsonProperty(Required = Required.Always)] public float[] Pos;
        [JsonProperty(Required = Required.Always)] public float[] Size;
        public float Rot;
    }
}
