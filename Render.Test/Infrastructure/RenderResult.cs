using Heroes.Core.Components;
using Heroes.Core.Components.LogicalTree;
using Heroes.UI.Console.Render.Decorators;

namespace Heroes.UI.Console.Render.Infrastructure
{
    internal class RenderResult
    {
        public IComponent Component { get; set; }

        public IRenderedComponent Prerender { get; set; }

        public IRenderedComponent Render { get; set; }

        public IEnumerable<IDecorator> Decorators { get; set; }

        public Style Style { get; set; }
    }

    public class NonDecoratedComponent : IDecoratedComponent
    {
        private readonly IRenderedComponent _component;

        public NonDecoratedComponent(IRenderedComponent component, Style style)
        {
            _component = component;
            Style = style;
            _component.DemensionIncreased += OnDemensionIncreased;
        }

        public Style Style { get; }

        public int Height => _component.Height;

        public int Width => _component.Width;

        public int X => _component.X;

        public int Y => _component.Y;

        public event DemensionIncreased DemensionIncreased;

        private void OnDemensionIncreased(int width, int height)
        {
            DemensionIncreased?.Invoke(width, height);
        }

        public void Dispose()
        {
            _component.Dispose();
            _component.DemensionIncreased -= OnDemensionIncreased;
        }

        public void Mount(int xOffset, int yOffset)
        {
            _component.Mount(xOffset, yOffset);
        }

        public Size Prerender() => _component.Prerender();
    }
}
