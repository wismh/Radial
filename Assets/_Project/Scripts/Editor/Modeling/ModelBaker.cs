using System;
using System.Collections.Generic;
using System.IO;
using _Project.Hole;
using _Project.Simulation;
using UnityEditor;
using UnityEngine;

namespace _Project.Editor.Modeling
{
    /// <summary>Models of the game made by code. Existing assets are updated in place, so references survive.</summary>
    public static class ModelBaker
    {
        public const string Folder = "Assets/_Project/Art/Models";

        /// <summary>
        /// The eye looks from above, which stretches round bodies along the screen. Flat ones keep their outline.
        /// </summary>
        private const float Flatness = 0.55f;

        private static readonly Color32 White = new(255, 255, 255, 255);
        private static readonly Color32 Red = new(217, 58, 48, 255);
        private static readonly Color32 Cream = new(255, 244, 228, 255);
        private static readonly Color32 Wicker = new(176, 112, 62, 255);
        private static readonly Color32 DarkWicker = new(122, 72, 40, 255);

        [MenuItem("Tools/Radial/Rebuild Models")]
        public static void RebuildAll()
        {
            Directory.CreateDirectory(Folder);
            Bake("block", builder => builder.AddBox(Vector3.zero, Vector3.one, White));
            Bake("funnel", BuildFunnel);
            Bake("envelope", BuildEnvelope);
            Bake("basket", BuildBasket);
            Bake("cloud_a", builder => BuildCloud(builder, 5));
            Bake("cloud_b", builder => BuildCloud(builder, 11));
            Bake("cloud_c", builder => BuildCloud(builder, 23));
            AssetDatabase.SaveAssets();
        }

        private static void Bake(string name, Action<MeshBuilder> build)
        {
            string path = $"{Folder}/{name}.asset";
            var mesh = AssetDatabase.LoadAssetAtPath<Mesh>(path);

            if (mesh == null)
            {
                mesh = new Mesh { name = name };
                AssetDatabase.CreateAsset(mesh, path);
            }

            var builder = new MeshBuilder();
            build(builder);
            builder.Fill(mesh);
            EditorUtility.SetDirty(mesh);
        }

        /// <summary>Rim like a tube, then the funnel down to the core. Its axis looks at the player.</summary>
        private static void BuildFunnel(MeshBuilder builder)
        {
            const int tubeSteps = 8;
            const int funnelSteps = 18;
            const float tube = 0.1f;
            const float inner = HoleView.ModelRadius - tube * 2f;
            var profile = new List<Vector2>();

            for (int i = 0; i <= tubeSteps; i++)
            {
                float angle = Mathf.PI * i / tubeSteps;
                profile.Add(new Vector2(inner + tube + Mathf.Cos(angle) * tube, Mathf.Sin(angle) * tube * 1.6f));
            }

            for (int i = 1; i <= funnelSteps; i++)
            {
                float share = 1f - i / (float)funnelSteps;
                profile.Add(new Vector2(inner * share, -FunnelShape.DepthAt(share)));
            }

            builder.Place = Matrix4x4.Rotate(Quaternion.Euler(-90f, 0f, 0f));
            Lathe.Turn(builder, profile, 72, _ => White);
        }

        private static void BuildEnvelope(MeshBuilder builder)
        {
            const int gores = 12;
            const int sectorsPerGore = 3;
            List<Vector2> profile = Lathe.Smooth(
                new Vector2[]
                {
                    new(0.13f, -0.36f), new(0.19f, -0.27f), new(0.33f, -0.1f), new(0.45f, 0.07f), new(0.49f, 0.24f),
                    new(0.45f, 0.42f), new(0.34f, 0.57f), new(0.18f, 0.66f), new(0f, 0.69f),
                },
                3);
            builder.Place = Matrix4x4.Scale(new Vector3(1f, 1f, Flatness));
            Lathe.Turn(builder, profile, gores * sectorsPerGore, sector => sector / sectorsPerGore % 2 == 0 ? Red : Cream);
            builder.Place *= Matrix4x4.Translate(new Vector3(0f, -0.37f, 0f));
            Lathe.Turn(builder, new Vector2[] { new(0.135f, -0.02f), new(0.145f, 0.02f) }, gores, _ => DarkWicker);
        }

        /// <summary>Around its own pivot, the place where the ropes are tied.</summary>
        private static void BuildBasket(MeshBuilder builder)
        {
            builder.AddBox(new Vector3(0f, -0.24f, 0f), new Vector3(0.22f, 0.17f, 0.2f), Wicker);
            builder.AddBox(new Vector3(0f, -0.15f, 0f), new Vector3(0.25f, 0.035f, 0.23f), DarkWicker);
            builder.AddBox(new Vector3(0f, -0.33f, 0f), new Vector3(0.235f, 0.03f, 0.215f), DarkWicker);

            foreach (float x in new[] { -1f, 1f })
            {
                foreach (float z in new[] { -1f, 1f })
                {
                    builder.AddBox(
                        new Vector3(x * 0.1f, -0.03f, z * 0.08f), new Vector3(0.014f, 0.22f, 0.014f), DarkWicker);
                }
            }
        }

        private static void BuildCloud(MeshBuilder builder, int seed)
        {
            const int puffs = 6;
            var random = new System.Random(seed);
            var profile = new List<Vector2>();

            for (int i = 0; i <= 8; i++)
            {
                float angle = Mathf.PI * (i / 8f - 0.5f);
                profile.Add(new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)));
            }

            for (int i = 0; i < puffs; i++)
            {
                float side = i / (puffs - 1f) * 2f - 1f;
                float radius = Mathf.Lerp(1.1f, 0.45f, Mathf.Abs(side)) * (0.8f + 0.4f * (float)random.NextDouble());
                var center = new Vector3(side * 2.2f, radius * 0.35f, ((float)random.NextDouble() - 0.5f) * 0.8f);
                builder.Place = Matrix4x4.TRS(center, Quaternion.identity, new Vector3(radius, radius * 0.75f, radius * 0.6f));
                Lathe.Turn(builder, profile, 14, _ => White);
            }
        }
    }
}
