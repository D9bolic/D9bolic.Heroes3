using Heroes.Core.Components;
using System.ComponentModel;
using System.Drawing;
using System.Reflection;

namespace Heroes.UI.Console.Render
{
    internal interface IRenderEngine
    {
        void Render(IGrid grid);
    }

    internal class ConsoleRenderEngine : ConsoleRenderBase, IRenderEngine
    {
        private readonly IEnumerable<IComponentRender> _renders;

        public ConsoleRenderEngine(IEnumerable<IComponentRender> renders)
        {
            _renders = renders;
        }

        public void Render(IGrid grid)
        {
            System.Console.Clear();

            System.Console.Write("\x1b[3J");
            System.Console.SetCursorPosition(0, 0);
            var renderedGrid = new IRenderGrid[grid.Columns, grid.Rows];
            for (int y = 0; y < grid.Rows; y++)
            {
                for (int x = 0; x < grid.Columns; x++)
                {
                    var cell = grid[x, y];
                    if (cell.Component is null)
                    {
                        renderedGrid[x, y] = new EmptyGrid();
                        continue;
                    }

                    var render = _renders
                        .FirstOrDefault(x => x.ApplicableType.IsAssignableFrom(cell.Component.GetType()));

                    if (render is null)
                    {
                        renderedGrid[x, y] = new EmptyGrid();
                        continue;
                    }

                    var componentSize = render.Render(cell.Component);
                    renderedGrid[x, y] = componentSize;
                }
            }

            // System.Console.SetCursorPosition(0, maxHegiht);
        }
    }
}
