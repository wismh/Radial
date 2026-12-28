using System.Collections.Generic;
using System.Linq;
using _Project.Content;
using _Project.Editor.Slicing;
using _Project.Levels;
using UnityEditor;
using UnityEngine;

namespace _Project.Editor.Content
{
    /// <summary>
    /// Shows a block as the player will meet it, with the validator's verdict. Reads the files again on every repaint
    /// request, so the picture follows the text editor (or the AI) that changes them.
    /// </summary>
    public sealed class BlockPreviewWindow : EditorWindow
    {
        private const float Margin = 12f;

        private static readonly Color Sky = new(0.45f, 0.6f, 0.5f);
        private static readonly Color Static = Color.white;
        private static readonly Color Dynamic = new(1f, 0.93f, 0.75f);
        private static readonly Color Moving = new(0.8f, 0.93f, 1f);
        private static readonly Color Wall = new(0.2f, 0.2f, 0.215f);

        private JsonLevelContent _content;
        private ShapeCatalog _shapes;
        private IReadOnlyList<string> _errors;
        private int _selected;

        [MenuItem("Tools/Radial/Block Preview")]
        private static void Open() => GetWindow<BlockPreviewWindow>("Block Preview");

        private void OnEnable() => Reload();

        private void OnFocus() => Reload();

        private void OnGUI()
        {
            string[] names = _content.Blocks.Select(b => $"{b.Difficulty}/{b.Id}").ToArray();
            _selected = Mathf.Clamp(EditorGUILayout.Popup("Block", _selected, names), 0, names.Length - 1);

            if (GUILayout.Button("Reload"))
            {
                Reload();
            }

            foreach (string error in _errors)
            {
                EditorGUILayout.HelpBox(error, MessageType.Error);
            }

            EditorGUILayout.LabelField("White: static, blue: moves by itself, sand: falls and is pushed.");
            Rect area = GUILayoutUtility.GetRect(10f, 10f, GUILayout.ExpandWidth(true), GUILayout.ExpandHeight(true));

            if (Event.current.type == EventType.Repaint)
            {
                Draw(_content.Blocks[_selected], area);
            }
        }

        private void Reload()
        {
            AssetDatabase.Refresh();
            _content = new JsonLevelContent();
            _shapes = AssetDatabase.LoadAssetAtPath<ShapeCatalog>(ShapeBaker.CatalogPath);
            _errors = ContentMenu.FindErrors();
            Repaint();
        }

        private void Draw(BlockDefinition block, Rect area)
        {
            float width = PlayField.HalfWidth * 2f;
            float scale = Mathf.Min((area.width - Margin * 2f) / width, (area.height - Margin * 2f) / block.Height);
            var origin = new Vector3(area.center.x, area.yMax - Margin, 0f);
            Matrix4x4 toWindow = Matrix4x4.TRS(origin, Quaternion.identity, new Vector3(scale, -scale, 1f));

            EditorGUI.DrawRect(
                new Rect(origin.x - width * scale * 0.5f, origin.y - block.Height * scale, width * scale, block.Height * scale),
                Sky);

            foreach (WallDefinition wall in block.Walls)
            {
                Matrix4x4 place = toWindow * Place(wall.Center, wall.Rotation);
                Vector2 half = new Vector2(wall.Size.X, wall.Size.Y) * 0.5f;
                Handles.color = Wall;
                Handles.DrawAAConvexPolygon(
                    place.MultiplyPoint3x4(new Vector3(-half.x, -half.y)),
                    place.MultiplyPoint3x4(new Vector3(-half.x, half.y)),
                    place.MultiplyPoint3x4(new Vector3(half.x, half.y)),
                    place.MultiplyPoint3x4(new Vector3(half.x, -half.y)));
            }

            foreach (ObstacleDefinition obstacle in block.Obstacles)
            {
                DrawObstacle(obstacle, toWindow * Place(obstacle.Position, obstacle.Rotation));
            }
        }

        private void DrawObstacle(ObstacleDefinition obstacle, Matrix4x4 place)
        {
            Mesh mesh = _shapes.Get(obstacle.ShapeId).Whole;
            Vector3[] vertices = mesh.vertices;
            int[] triangles = mesh.triangles;
            bool moves = obstacle.Motion.Type != MotionType.None;
            Handles.color = obstacle.Body == BodyKind.Dynamic ? Dynamic : moves ? Moving : Static;

            for (int i = 0; i < triangles.Length; i += 3)
            {
                Handles.DrawAAConvexPolygon(
                    place.MultiplyPoint3x4(vertices[triangles[i]]),
                    place.MultiplyPoint3x4(vertices[triangles[i + 1]]),
                    place.MultiplyPoint3x4(vertices[triangles[i + 2]]));
            }
        }

        private static Matrix4x4 Place(Point2 position, float degrees) =>
            Matrix4x4.TRS(new Vector3(position.X, position.Y), Quaternion.Euler(0f, 0f, degrees), Vector3.one);
    }
}
