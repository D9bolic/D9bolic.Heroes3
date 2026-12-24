using Heroes.Core.Components;
using Heroes.UI.Console.Render.Decorators;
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
            var renderedGrid = new IRenderedComponent[grid.Columns, grid.Rows];
            for (int y = 0; y < grid.Rows; y++)
            {
                for (int x = 0; x < grid.Columns; x++)
                {
                    var cell = grid[x, y];
                    if (cell.Component is null)
                    {
                        renderedGrid[x, y] = new VirtualConsole();
                        continue;
                    }

                    var render = _renders
                        .FirstOrDefault(x => x.ApplicableType.IsAssignableFrom(cell.Component.GetType()));

                    if (render is null)
                    {
                        renderedGrid[x, y] = new VirtualConsole();
                        continue;
                    }

                    var componentSize = render.Render(cell);
                    renderedGrid[x, y] = componentSize;
                }
            }

            var emptyCell = new RenderCell(" ", ConsoleColor.Black, ConsoleColor.Gray);
            var currentRow = 0;
            var currentCollumn = 0;
            var hightDecorators = renderedGrid.GetHightDecorators();
            var widthDecorators = renderedGrid.GetWidthDecorators();

            var borderDecorator = new BorderDecorator();
            var spanBorderAlligment = new HorizontalAlligmentDecorator((renderedGrid.GetCollumns() - 1) * BorderDecorator.ExtraRows, AlligmentDemension.Relative);
            for (int y = 0; y < renderedGrid.GetRows(); y++)
            {
                var hightDecoratortion = hightDecorators[y];
                for (int x = 0; x < renderedGrid.GetCollumns(); x++)
                {
                    var renderedComponent = renderedGrid[x, y];
                    var cell = grid[x, y];
                    if (cell.Component is null)
                    {
                        renderedGrid[x, y] = new VirtualConsole();
                        continue;
                    }

                    if(renderedComponent.Span == CellsSpan.None)
                    {
                        renderedGrid[x, y] = renderedComponent.ApplyDecorators(new[] 
                        {
                            hightDecoratortion,
                            widthDecorators.Single[x],
                            borderDecorator,
                        });
                    }
                    else
                    {
                        renderedGrid[x, y] = renderedComponent.ApplyDecorators(new[] 
                        {
                            hightDecoratortion, 
                            widthDecorators.Span,
                            spanBorderAlligment,
                            borderDecorator });
                    }
                }
            }

            for (int y = 0; y < renderedGrid.GetRows(); y++)
            {
                var height = 0;
                var width = 0;

                SetCursorPosition(0, currentRow);
                for (int x = 0; x < renderedGrid.GetCollumns(); x++)
                {
                    var renderedComponent = renderedGrid[x, y];

                    for (int h = 0; h < renderedComponent.Height; h++)
                    {
                        SetCursorPosition(width, currentRow + h);
                        for (int w = 0; w < renderedComponent.Width; w++)
                        {
                            var cell = renderedComponent[w, h];
                            System.Console.BackgroundColor = cell.BackgroundColor;
                            System.Console.ForegroundColor = cell.ForegroundColor;
                            System.Console.Write(cell.Character);
                        }
                    }
                    width += renderedComponent.Width;
                    if (renderedComponent.Span == CellsSpan.None)
                    {
                        height = Math.Max(height, renderedComponent.Height);
                    }
                }

                currentRow += height;
            }
        }
    }

    record WidthCalculation(IDecorator[] Single, IDecorator Span);

    internal static class GridExtensions
    {
        public static int GetRows(this IRenderedComponent[,] cells) => cells.GetLength(1);

        public static int GetCollumns(this IRenderedComponent[,] cells) => cells.GetLength(0);

        public static IRenderedComponent ApplyDecorators(this IRenderedComponent component, IEnumerable<IDecorator> decorators)
        {
            return decorators.Aggregate(
                component,
                (current, decorator) => decorator.Decorate(current)
            );
        }

        public static WidthCalculation GetWidthDecorators(this IRenderedComponent[,] renderedGrid)
        {
            var singleResult = new int[renderedGrid.GetCollumns()];
            for (int x = 0; x < renderedGrid.GetCollumns(); x++)
            {
                for (int y = 0; y < renderedGrid.GetRows(); y++)
                {
                    if (renderedGrid[x, y].Span == CellsSpan.Rows)
                    {
                        continue;
                    }

                    singleResult[x] = Math.Max(singleResult[x], renderedGrid[x, y].Width);
                }
            }

            var spanResult = 0;
            for (int x = 0; x < renderedGrid.GetCollumns(); x++)
            {
                for (int y = 0; y < renderedGrid.GetRows(); y++)
                {
                    if (renderedGrid[x, y].Span != CellsSpan.Rows)
                    {
                        continue;
                    }

                    spanResult = Math.Max(spanResult, renderedGrid[x, y].Width);
                }
            }

            var composedSingles = singleResult.Sum();
            if (spanResult > composedSingles)
            {
                var diff = spanResult - composedSingles;
                (int quotient, int remainder) = Math.DivRem(diff, singleResult.Count());
                for (int i = 0; i < singleResult.Length; i++)
                {
                    singleResult[i] = singleResult[i] + quotient;
                }

                for (int i = 0; i < remainder; i++)
                {
                    singleResult[i] = singleResult[i] + 1;
                }
            }
            else
            {
                spanResult = composedSingles;
            }

            var singleCalculation = singleResult.Select(x => new HorizontalAlligmentDecorator(x)).ToArray();
            return new WidthCalculation(singleCalculation, new HorizontalAlligmentDecorator(spanResult));
        }

        public static IDecorator[] GetHightDecorators(this IRenderedComponent[,] renderedGrid)
        {
            var result = new int[renderedGrid.GetRows()];
            for (int y = 0; y < renderedGrid.GetRows(); y++)
            {
                for (int x = 0; x < renderedGrid.GetCollumns(); x++)
                {
                    result[y] = Math.Max(result[y], renderedGrid[x, y].Height);
                }
            }

            return result.Select(x => new VerticalAlligmentDecorator(x)).ToArray();
        }
    }
}
