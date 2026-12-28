namespace _Project.Levels
{
    /// <summary>Port to the sliced shapes blocks refer to by id.</summary>
    public interface IShapeLibrary
    {
        bool TryGetFootprint(string shapeId, out ShapeFootprint footprint);
    }
}
