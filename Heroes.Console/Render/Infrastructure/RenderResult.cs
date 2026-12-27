using Heroes.Core.Components;
using Heroes.UI.Console.Render.Decorators;

namespace Heroes.UI.Console.Render.Infrastructure
{
    internal class RenderResult
    {
        public IComponent Component { get; set; }

        public IRenderedComponent Prerender { get; set; }

        public IRenderedComponent Render { get; set; }

        public IEnumerable<IDecorator> Decorators { get; set; }

        public int OffsetX { get; set; }

        public int OffsetY { get; set; }

        public SemaphoreSlim RenderLock { get; } = new SemaphoreSlim(1, 1);
    }
}
