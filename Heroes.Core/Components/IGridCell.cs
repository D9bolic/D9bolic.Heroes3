namespace Heroes.Core.Components
{
    public interface IGridCell
    {
        IComponent Component { get; }

        CellsSpan Span { get; }
    }
}
