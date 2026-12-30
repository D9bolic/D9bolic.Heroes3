namespace Heroes.Core.Components.LogicalTree
{
    public interface IGridCell 
    {
        IComponent Component { get; }

        Style Style { get; }
    }


    public class GridCell : IGridCell
    {
        private GridCell()
        {

        }

        public GridCell(IComponent component, Style style)
        {
            Component = component;
            Style = style;
        }

        public IComponent Component { get; init; }

        public Style Style { get; init; }

        private static IGridCell _emptyCell = new GridCell();

        public static IGridCell EmptyCell => _emptyCell;
    }
}
