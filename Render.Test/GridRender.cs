using Heroes.Core.Components;
using Heroes.Core.Components.LogicalTree;
using Heroes.Core.Components.Menues;
using Heroes.Core.Components.Text;
using Heroes.UI.Console.Render.Infrastructure;
using Render.Test.Infrastructure;

namespace Heroes.UI.Console.Render.Common
{
    internal class GridRender : IComponentRender
    {
        private readonly IRenderStore _renderStore;

        public GridRender(IRenderStore renderStore)
        {
            _renderStore = renderStore;
        }

        public Type ApplicableType => typeof(IGrid);

        public IRenderedComponent Render(IComponent component, IEnumerable<IComponentRender> renders)
        {
            var element = (component as IGrid);
            return new GridRenderedComponent(element, _renderStore, renders);
        }

        private class GridRenderedComponent : ConsoleComponentaBase<IGrid>
        {
            private readonly IRenderStore _renderStore;
            private readonly IEnumerable<IComponentRender> renders;
            private RenderResult [,] renderedGrid;

            public GridRenderedComponent(IGrid item, IRenderStore renderStore, IEnumerable<IComponentRender> renders)
                : base(item)
            {
                _renderStore = renderStore;
                this.renders = renders;
            }

            protected override void Render()
            {
                var height = 0;

                for (int y = 0; y < Component.Rows; y++)
                {
                    var rowWidth = 0;
                    var rowHeight = 0;
                    for (int x = 0; x < Component.Columns; x++)
                    {
                        var component = renderedGrid[x, y].Render;
                        component.Mount(X + rowWidth, Y + height);
                        rowWidth += component.Width;
                        rowHeight = Math.Max(rowHeight, component.Height);
                    }

                    height += rowHeight;
                }
            }

            public override void Dispose()
            {
                for (int y = 0; y < Component.Rows; y++)
                {
                    for (int x = 0; x < Component.Columns; x++)
                    {
                        renderedGrid[x, y].Render.Dispose();
                    }
                }

                base.Dispose();
            }

            private void OnItemDemensionIncreased(int width, int height)
            {
                Mount(X, Y);
                Render();
            }

            public override Size Prerender()
            {
                renderedGrid = new RenderResult[Component.Columns, Component.Rows];
                for (int y = 0; y < Component.Rows; y++)
                {
                    for (int x = 0; x < Component.Columns; x++)
                    {
                        var cell = Component[x, y];
                        if (cell is null)
                        {
                            continue;
                        }
                        var componentRender = _renderStore.GetRender(cell.Component, renders);
                        var consoleComponent = componentRender.Render(cell.Component, renders);
                        consoleComponent.Prerender();
                        renderedGrid[x, y] = new RenderResult
                        {
                            Component = cell.Component!,
                            Prerender = consoleComponent,
                            Style = cell.Style,
                        };
                    }
                }

                renderedGrid = renderedGrid.Decorate();

                var width = 0;
                var height = 0;

                for (int y = 0; y < Component.Rows; y++)
                {
                    var rowWidth = 0;
                    var rowHeight = 0;
                    for (int x = 0; x < Component.Columns; x++)
                    {
                        var size = renderedGrid[x, y].Render.Prerender();
                        renderedGrid[x, y].Prerender.DemensionIncreased += OnItemDemensionIncreased;
                        rowWidth += size.Width;
                        rowHeight = Math.Max(rowHeight, size.Height);
                    }
                    height += rowHeight;
                    width = Math.Max(width, rowWidth);
                }

                return new Size(width, height);
            }
        }
    }
}
