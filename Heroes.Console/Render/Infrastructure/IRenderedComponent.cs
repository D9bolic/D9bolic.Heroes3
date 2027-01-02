using Heroes.Core.Components.LogicalTree;

namespace Heroes.UI.Console.Render;

public interface IRenderedComponent
{
    public int Height { get; }

    public int Width { get; }

    public IRenderCell this[int col, int row] { get; }

    public Style Style { get; }

    public List<IRenderedComponent> Children { get; }

    public void Render(int x, int y);
}
