using Heroes.Core.Components.LogicalTree;
using Heroes.UI.Console.Render.Infrastructure;
using Render.Test.Infrastructure;

namespace Heroes.UI.Console.Render;

public interface IRenderedComponent : IDisposable
{
    public int Height { get; }

    public int Width { get; }

    public int X { get; }

    public int Y { get; }

    public void Mount(int xOffset, int yOffset);

    public Size Prerender();

    public event DemensionIncreased DemensionIncreased;
}

public interface IDecoratedComponent : IRenderedComponent
{
    Style Style { get; }
}

public delegate void DemensionIncreased(int width, int height);
