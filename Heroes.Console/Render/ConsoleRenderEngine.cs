using Heroes.Core.Components;
using Heroes.Core.Components.LogicalTree;
using Heroes.UI.Console.Render.Infrastructure;
using System.Collections.Concurrent;
using System.Text;

namespace Heroes.UI.Console.Render
{
    internal interface IRenderStore
    {
        IComponentRender GetRender(IComponent component, IEnumerable<IComponentRender> renders);
    }

    internal class RenderStore : IRenderStore
    {
        private readonly ConcurrentDictionary<Type, IComponentRender> RendersCache = new();

        public IComponentRender GetRender(IComponent component, IEnumerable<IComponentRender> renders)
        {
            return RendersCache.GetOrAdd(component.GetType(), type => renders
                            .First(x => x.ApplicableType.IsAssignableFrom(type)));
        }

    }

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

        private SemaphoreSlim consoleLock = new SemaphoreSlim(1, 1);

        private ReaderWriterLockSlim readerWriterLockSlim = new ReaderWriterLockSlim();

        CancellationTokenSource cancellationTokenSource = new CancellationTokenSource();


        public ConsoleRenderEngine(IEnumerable<IComponentRender> renders, IRenderStore renderStore)
        {
            _renders = renders;
            this.renderStore = renderStore;
        }

        public void RenderComponent(IGridCell cell, IGrid grid)
        {
            readerWriterLockSlim.EnterUpgradeableReadLock();
            try
            {
                var type = cell.Component.GetType();
                if (!LastRender.TryGetValue(cell.Component, out var _lastRender))
                {
                    Render(grid);
                    return;
                }

                var prerender = renderStore.GetRender(cell.Component, _renders).Render(cell.Component, cell.Style, _renders);
                if (_lastRender.Prerender.Width < prerender.Width || _lastRender.Prerender.Height < prerender.Height)
                {
                    Render(grid);
                    return;
                }

                _lastRender.RenderLock.Wait();
                try
                {
                    var decorated = prerender.ApplyDecorators(_lastRender.Decorators);
                    RenderedComponent(new ComponentRerender
                    {
                        From = _lastRender.Render,
                        To = decorated,
                        OffsetX = _lastRender.OffsetX,
                        OffsetY = _lastRender.OffsetY,
                    }, cancellationTokenSource.Token);
                    _lastRender.Prerender = prerender;
                    _lastRender.Render = decorated;
                }
                finally
                {
                    _lastRender.RenderLock.Release();
                }
            }
            finally
            {
                readerWriterLockSlim.ExitUpgradeableReadLock();
            }
        }

        public void Render(IGrid grid)
        {
            cancellationTokenSource.Cancel();
            cancellationTokenSource = new CancellationTokenSource();
            readerWriterLockSlim.EnterWriteLock();
            try
            {
                System.Console.Clear();

                System.Console.Write("\x1b[3J");
                LastRender.Clear();
                var renderedGrid = new RenderResult[grid.Columns, grid.Rows];
                for (int y = 0; y < grid.Rows; y++)
                {
                    for (int x = 0; x < grid.Columns; x++)
                    {
                        var cell = grid[x, y];
                        if (cell is null)
                        {
                            continue;
                        }
                        var componentRender = renderStore.GetRender(cell.Component, _renders);


                        var prerender = componentRender.Render(cell.Component, cell.Style, _renders);
                        renderedGrid[x, y] = new RenderResult
                        {
                            Component = cell.Component!,
                            Prerender = prerender,
                        };
                        LastRender.TryAdd(cell.Component, renderedGrid[x, y]);
                    }
                }

                renderedGrid = renderedGrid.Decorate();
                var currentRow = 0;

                var _batchBuilder = new StringBuilder(65536);
                for (int y = 0; y < renderedGrid.GetRows(); y++)
                {
                    var height = 0;
                    var width = 0;

                    for (int x = 0; x < renderedGrid.GetCollumns(); x++)
                    {
                        var renderedComponent = renderedGrid[x, y];
                        if (renderedComponent is null)
                        {
                            continue;
                        }

                        renderedComponent.OffsetX = width;
                        renderedComponent.OffsetY = currentRow;
                        width += renderedComponent.Render.Width;
                        height = Math.Max(height, renderedComponent.Render.Height);
                    }

                    currentRow += height;
                }

                var tasks = new List<Task>();
                foreach (var cell in renderedGrid)
                {
                    if (cell is null)
                    {
                        continue;
                    }

                    tasks.Add(Task.Run(() => RenderedComponent(new ComponentRerender
                    {
                        From = new VirtualConsole(),
                        To = cell.Render,
                        OffsetX = cell.OffsetX,
                        OffsetY = cell.OffsetY,
                    }, cancellationTokenSource.Token)));
                }

                Task.WaitAll(tasks);
            }
            finally
            {
                readerWriterLockSlim.ExitWriteLock();
            }
        }

        private void RenderedComponent(ComponentRerender dto, CancellationToken cancellationToken)
        {
            var _batchBuilder = new StringBuilder(65536);
            for (int y = 0; y < dto.To.Height; y++)
            {
                for (int x = 0; x < dto.To.Width; x++)
                {
                    var from = dto.From.Width <= x || dto.From.Height <= y
                        ? new RenderCell("\0", RgbColor.Black, RgbColor.Black)
                        : dto.From[x, y];
                    var to = dto.To[x, y];

                    if (from.BackgroundColor == to.BackgroundColor &&
                        from.ForegroundColor == to.ForegroundColor && 
                        from.Character == to.Character)
                    {
                        continue;
                    }

                    var fg = to.ForegroundColor;
                    var bg = to.BackgroundColor;
                    _batchBuilder.Append($"\x1b[{dto.OffsetY + y + 1};{dto.OffsetX + x + 1}H");
                    _batchBuilder.Append($"\x1b[38;2;{fg.R};{fg.G};{fg.B}m");
                    _batchBuilder.Append($"\x1b[48;2;{bg.R};{bg.G};{bg.B}m");
                    _batchBuilder.Append(to.Character);
                }
            }

            if (cancellationToken.IsCancellationRequested)
            {
                return;
            };

            consoleLock.Wait();
            try
            {
                System.Console.Out.Write(_batchBuilder);
            }
            finally 
            {
                consoleLock.Release(); 
            }
        }
    }
}
