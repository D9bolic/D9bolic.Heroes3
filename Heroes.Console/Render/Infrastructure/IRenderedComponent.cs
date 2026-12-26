using Heroes.Core.Components.LogicalTree;

namespace Heroes.UI.Console.Render;

public interface IRenderedComponent
{
    public int Height { get; }

    public int Width { get; }

    public IRenderCell this[int col, int row] { get; }

    VerticalAlligment VerticalAlligment { get; }

    HorizontalAlligment HorizontalAlligment { get; }

    public CellsSpan Span { get; }
}
