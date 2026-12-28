using System;
using System.Collections.Generic;
using System.Linq;
using _Project.Levels;
using Newtonsoft.Json;
using UnityEngine;

namespace _Project.Content
{
    /// <summary>Level library from Resources/Levels. A new file in Blocks is a new block, nothing else to register.</summary>
    public sealed class JsonLevelContent : ILevelContent
    {
        public const string BlocksFolder = "Levels/Blocks";
        public const string TemplatesFolder = "Levels/Templates";
        public const string CampaignFile = "Levels/campaign";

        public JsonLevelContent()
        {
            Blocks = LoadAll(BlocksFolder, LevelJson.ParseBlock);
            Templates = LoadAll(TemplatesFolder, LevelJson.ParseTemplate);
            Campaign = Parse(Resources.Load<TextAsset>(CampaignFile), LevelJson.ParseCampaign);
        }

        public IReadOnlyList<BlockDefinition> Blocks { get; }

        public IReadOnlyList<LevelTemplate> Templates { get; }

        public Campaign Campaign { get; }

        private static T[] LoadAll<T>(string folder, Func<string, T> parse)
        {
            return Resources.LoadAll<TextAsset>(folder)
                .OrderBy(file => file.name, StringComparer.Ordinal)
                .Select(file => Parse(file, parse))
                .ToArray();
        }

        private static T Parse<T>(TextAsset file, Func<string, T> parse)
        {
            try
            {
                return parse(file.text);
            }
            catch (JsonException error)
            {
                throw new FormatException($"Level file '{file.name}' is broken: {error.Message}", error);
            }
        }
    }
}
