using System.Collections.Generic;
using _Project.Content;
using _Project.Editor.Slicing;
using _Project.Levels;
using UnityEditor;
using UnityEngine;

namespace _Project.Editor.Content
{
    /// <summary>Checks level files without starting the game.</summary>
    public static class ContentMenu
    {
        [MenuItem("Tools/Radial/Validate Content")]
        public static void Validate()
        {
            AssetDatabase.Refresh();
            IReadOnlyList<string> errors = FindErrors();

            foreach (string error in errors)
            {
                Debug.LogError(error);
            }

            if (errors.Count == 0)
            {
                Debug.Log("Level content is valid.");
            }
        }

        public static IReadOnlyList<string> FindErrors()
        {
            var shapes = AssetDatabase.LoadAssetAtPath<ShapeCatalog>(ShapeBaker.CatalogPath);
            return new ContentValidator(new BlockValidator(shapes)).Validate(new JsonLevelContent());
        }
    }
}
