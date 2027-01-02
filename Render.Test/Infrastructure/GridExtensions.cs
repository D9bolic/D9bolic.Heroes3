using Heroes.UI.Console.Render.Decorators;

namespace Heroes.UI.Console.Render.Infrastructure
{
    internal static class GridExtensions
    {
        public static int GetRows(this IRenderedComponent[,] cells) => cells.GetLength(1);

        public static int GetCollumns(this IRenderedComponent[,] cells) => cells.GetLength(0);

        public static int GetRows(this RenderResult[,] cells) => cells.GetLength(1);

        public static int GetCollumns(this RenderResult[,] cells) => cells.GetLength(0);

        public static RenderResult[,] Decorate(this RenderResult[,] renderedGrid)
        {
            var hightDecorators = renderedGrid.GetHightDecorators();
            var widthDecorators = renderedGrid.GetWidthDecorators();

            var borderDecorator = new BorderDecorator();
            var spanBorderAlligment = new HorizontalAlligmentDecorator((renderedGrid.GetCollumns() - 1) * BorderDecorator.ExtraDemensions, AlligmentDemension.Relative);
            for (int y = 0; y < renderedGrid.GetRows(); y++)
            {
                var hightDecoratortion = hightDecorators[y];
                for (int x = 0; x < renderedGrid.GetCollumns(); x++)
                {
                    var renderedComponent = renderedGrid[x, y];
                    if (renderedComponent is null)
                    {
                        continue;
                    }

                    if (renderedComponent.Style.Span == CellsSpan.None)
                    {
                        renderedGrid[x, y].Decorators = new[]
                        {
                            hightDecoratortion,
                            widthDecorators.Single[x],
                            borderDecorator,
                        };
                        renderedGrid[x, y].Render = renderedGrid[x, y].ApplyDecorators(new[]
                        {
                            hightDecoratortion,
                            widthDecorators.Single[x],
                            borderDecorator,
                        });
                    }
                    else
                    {
                        renderedGrid[x, y].Render = renderedComponent.ApplyDecorators(new[]
                        {
                            hightDecoratortion,
                            widthDecorators.Span,
                            spanBorderAlligment,
                            borderDecorator,
                        });
                        renderedGrid[x, y].Decorators = new[]
                        {
                            hightDecoratortion,
                            widthDecorators.Span,
                            spanBorderAlligment,
                            borderDecorator,
                        };
                    }
                }
            }

            return renderedGrid;
        }

        public static IDecoratedComponent ApplyDecorators(this RenderResult render, IEnumerable<IDecorator> decorators)
        {
            IDecoratedComponent component = new NonDecoratedComponent(render.Prerender, render.Style);
            return decorators.Aggregate(
                component,
                (current, decorator) => decorator.Decorate(current)
            );
        }

        public static WidthCalculation GetWidthDecorators(this RenderResult[,] renderedGrid)
        {
            var singleResult = new int[renderedGrid.GetCollumns()];
            for (int x = 0; x < renderedGrid.GetCollumns(); x++)
            {
                for (int y = 0; y < renderedGrid.GetRows(); y++)
                {
                    if (renderedGrid[x, y] is null || renderedGrid[x, y].Style.Span == CellsSpan.Rows)
                    {
                        continue;
                    }

                    singleResult[x] = Math.Max(singleResult[x], renderedGrid[x, y].Prerender.Width);
                }
            }

            var spanResult = 0;
            for (int x = 0; x < renderedGrid.GetCollumns(); x++)
            {
                for (int y = 0; y < renderedGrid.GetRows(); y++)
                {
                    if (renderedGrid[x, y] is null || renderedGrid[x, y].Style.Span != CellsSpan.Rows)
                    {
                        continue;
                    }

                    spanResult = Math.Max(spanResult, renderedGrid[x, y].Prerender.Width);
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

        public static IDecorator[] GetHightDecorators(this RenderResult[,] renderedGrid)
        {
            var result = new int[renderedGrid.GetRows()];
            for (int y = 0; y < renderedGrid.GetRows(); y++)
            {
                for (int x = 0; x < renderedGrid.GetCollumns(); x++)
                {
                    if (renderedGrid[x, y] is null)
                    {
                        continue;
                    }

                    result[y] = Math.Max(result[y], renderedGrid[x, y].Prerender.Height);
                }
            }

            return result.Select(x => new VerticalAlligmentDecorator(x)).ToArray();
        }
    }
}
