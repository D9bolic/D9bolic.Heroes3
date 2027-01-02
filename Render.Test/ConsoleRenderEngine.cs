using Heroes.Core.Components;
using Heroes.Core.Components.LogicalTree;
using Heroes.UI.Console.Render.Infrastructure;
using System.Collections.Concurrent;
using System.Text;

namespace Heroes.UI.Console.Render
{

    internal interface IRenderEngine
    {
        void RenderComponent(IGridCell component, IGrid grid);

        void Render(IGrid grid);
    }

    internal class ConsoleRenderEngine : IRenderEngine
    {
        private readonly IEnumerable<IComponentRender> _renders;

        private readonly IRenderStore renderStore;

        private readonly ConcurrentDictionary<IComponent, RenderResult> LastRender = new();

        private IRenderedComponent rootComponent;

        public ConsoleRenderEngine(IEnumerable<IComponentRender> renders, IRenderStore renderStore)
        {
            _renders = renders;
            this.renderStore = renderStore;
        }

        public void RenderComponent(IGridCell cell, IGrid grid)
        {
        }


        public void Render(IGrid grid)
        {
            LastRender.Clear();
            var componentRender = renderStore.GetRender(grid, _renders);
            rootComponent = componentRender.Render(grid, _renders);
            var asd = rootComponent.Prerender();
            rootComponent.Mount(0, 0);
        }
    }
}

