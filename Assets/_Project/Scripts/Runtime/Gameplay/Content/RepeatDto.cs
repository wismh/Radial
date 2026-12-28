using Newtonsoft.Json;
using UnityEngine.Scripting;

namespace _Project.Content
{
    /// <summary>
    /// Copies an obstacle into a grid, so a wall of sixty tiles is one line. The obstacle itself is the bottom left
    /// copy; every second row is moved sideways by Shift, which makes bricks and honeycombs.
    /// </summary>
    [Preserve]
    internal sealed class RepeatDto
    {
        public int Columns = 1;
        public int Rows = 1;
        [JsonProperty(Required = Required.Always)] public float[] Step;
        public float Shift;
    }
}
