namespace Heroes.Core.Components
{
    public class GridCell : IGridCell
    {
        public GridCell(IComponent component) : this(component, CellsSpan.None)
        {
        }

        public GridCell(IComponent component, CellsSpan span)
        {
            Component = component;
            Span = span;
        }

        public IComponent Component { get; init; }

        public CellsSpan Span { get; init; }
    }
}
