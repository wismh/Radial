using System.Collections.Generic;
using System.Linq;
using _Project.Levels;
using UnityEngine;

namespace _Project.Content
{
    /// <summary>All sliced shapes. Blocks name them by id.</summary>
    [CreateAssetMenu(menuName = "Configurations/Content/" + nameof(ShapeCatalog), fileName = nameof(ShapeCatalog))]
    public sealed class ShapeCatalog : ScriptableObject, IShapeLibrary
    {
        [SerializeField] private SlicedShape[] shapes;

        public IReadOnlyList<SlicedShape> Shapes => shapes;

        public SlicedShape Get(string shapeId) =>
            Find(shapeId) ?? throw new KeyNotFoundException($"Shape '{shapeId}' is not in the catalog.");

        public bool TryGetFootprint(string shapeId, out ShapeFootprint footprint)
        {
            footprint = Find(shapeId)?.Footprint;
            return footprint != null;
        }

        // The array holds real assets only, so a plain reference check is enough.
        private SlicedShape Find(string shapeId) => shapes.FirstOrDefault(shape => shape.Id == shapeId);

#if UNITY_EDITOR
        public void Fill(SlicedShape[] slicedShapes) => shapes = slicedShapes;
#endif
    }
}
