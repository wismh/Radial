using System.Collections.Generic;
using System.Linq;
using _Project.Levels;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using Newtonsoft.Json.Serialization;

namespace _Project.Content
{
    /// <summary>
    /// JSON to level definitions. An unknown field is an error, not a silent default: files are written by hand or by
    /// AI, and a typo must not turn into a strange level.
    /// </summary>
    public static class LevelJson
    {
        private static readonly JsonSerializerSettings Settings = new()
        {
            MissingMemberHandling = MissingMemberHandling.Error,
            ContractResolver = new CamelCasePropertyNamesContractResolver(),
            Converters = { new StringEnumConverter { AllowIntegerValues = false } },
        };

        public static BlockDefinition ParseBlock(string json)
        {
            BlockDto dto = Parse<BlockDto>(json);
            return new BlockDefinition(
                dto.Id,
                dto.Difficulty,
                dto.Height,
                dto.Walls.Select(wall => new WallDefinition(Point(wall.Pos), Point(wall.Size), wall.Rot)).ToArray(),
                dto.Obstacles.SelectMany(Expand).ToArray());
        }

        public static LevelTemplate ParseTemplate(string json)
        {
            TemplateDto dto = Parse<TemplateDto>(json);
            return new LevelTemplate(dto.Id, dto.Steps);
        }

        public static Campaign ParseCampaign(string json) => new(Parse<CampaignDto>(json).Levels);

        private static T Parse<T>(string json) => JsonConvert.DeserializeObject<T>(json, Settings);

        private static IEnumerable<ObstacleDefinition> Expand(ObstacleDto dto)
        {
            Point2 first = Point(dto.Pos);

            if (dto.Repeat == null)
            {
                yield return Create(dto, first);
                yield break;
            }

            Point2 step = Point(dto.Repeat.Step);

            for (int row = 0; row < dto.Repeat.Rows; row++)
            {
                float shift = row % 2 == 1 ? dto.Repeat.Shift : 0f;

                for (int column = 0; column < dto.Repeat.Columns; column++)
                {
                    yield return Create(
                        dto, new Point2(first.X + column * step.X + shift, first.Y + row * step.Y));
                }
            }
        }

        private static ObstacleDefinition Create(ObstacleDto dto, Point2 position)
        {
            MotionDefinition motion = dto.Motion == null
                ? null
                : new MotionDefinition(dto.Motion.Type, dto.Motion.Amplitude, dto.Motion.Period);
            ActivationDefinition activation = dto.Activate == null
                ? null
                : new ActivationDefinition(dto.Activate.When, dto.Activate.Value);
            return new ObstacleDefinition(dto.Shape, position, dto.Rot, dto.Body, dto.Gravity, motion, activation);
        }

        private static Point2 Point(float[] pair)
        {
            if (pair.Length != 2)
            {
                throw new JsonSerializationException($"Expected [x, y], got {pair.Length} numbers.");
            }

            return new Point2(pair[0], pair[1]);
        }
    }
}
