using UnityEngine;

namespace _Project.Fragments
{
    /// <summary>The one mesh of all full cells: a unit cube around its centre, every side with its own 0..1 uv.</summary>
    public static class CubeMesh
    {
        private static readonly Vector3[] Sides =
        {
            Vector3.back, Vector3.forward, Vector3.left, Vector3.right, Vector3.up, Vector3.down,
        };

        public static Mesh Create()
        {
            var vertices = new Vector3[24];
            var normals = new Vector3[24];
            var uv = new Vector2[24];
            var triangles = new int[36];

            for (int side = 0; side < Sides.Length; side++)
            {
                Vector3 normal = Sides[side];
                Vector3 up = normal.y != 0f ? Vector3.forward : Vector3.up;
                Vector3 right = Vector3.Cross(normal, up);
                int first = side * 4;

                for (int corner = 0; corner < 4; corner++)
                {
                    var place = new Vector2(corner is 2 or 3 ? 1f : 0f, corner is 1 or 2 ? 1f : 0f);
                    vertices[first + corner] =
                        normal * 0.5f + right * (place.x - 0.5f) + up * (place.y - 0.5f);
                    normals[first + corner] = normal;
                    uv[first + corner] = place;
                }

                int index = side * 6;
                triangles[index] = first;
                triangles[index + 1] = first + 1;
                triangles[index + 2] = first + 2;
                triangles[index + 3] = first;
                triangles[index + 4] = first + 2;
                triangles[index + 5] = first + 3;
            }

            return new Mesh
            {
                name = "Fragment",
                hideFlags = HideFlags.DontSave,
                vertices = vertices,
                normals = normals,
                uv = uv,
                triangles = triangles,
            };
        }
    }
}
