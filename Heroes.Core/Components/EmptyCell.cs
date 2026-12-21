namespace Heroes.Core.Components
{
    public class EmptyCell : IGridCell
    {
        public IComponent Component => null;

        public CellsSpan Span => CellsSpan.None;
    }
}
