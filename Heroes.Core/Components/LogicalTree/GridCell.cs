namespace Heroes.Core.Components.LogicalTree
{
    public interface IGridCell
    {
        IComponent Component { get; }

        CellsSpan Span { get; }

        VerticalAlligment VerticalAlligment { get; }

        HorizontalAlligment HorizontalAlligment { get; }

    }

    public enum VerticalAlligment
    {
        Top,
        Center,
        Down,
    }

    public enum HorizontalAlligment
    {
        Left,
        Center,
        Right,
    }


    public class GridCell : IGridCell
    {
        public GridCell()
        {

        }

        public GridCell(IComponent component, HorizontalAlligment horizontalAlligment, VerticalAlligment verticalAlligment, CellsSpan span)
        {
            Component = component;
            Span = span;
            HorizontalAlligment = horizontalAlligment;
            VerticalAlligment = verticalAlligment;
        }

        public IComponent? Component { get; init; } = null;

        public CellsSpan Span { get; init; } = CellsSpan.None;

        public VerticalAlligment VerticalAlligment { get; init; } = VerticalAlligment.Center;

        public HorizontalAlligment HorizontalAlligment { get; init; } = HorizontalAlligment.Center;

        private static IGridCell _emptyCell = new GridCell();

        public static IGridCell EmptyCell => _emptyCell;
    }
}
