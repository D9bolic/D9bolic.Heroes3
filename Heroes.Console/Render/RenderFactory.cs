using Heroes.Core.Components;
using System.ComponentModel;
using System.Drawing;
using System.Reflection;

namespace Heroes.UI.Console.Render
{
    internal interface IRenderFactory
    {
        void Render(IGrid grid);
    }

    internal class RenderFactory : IRenderFactory
    {
        private readonly IEnumerable<IRender> _renders;

        public RenderFactory(IEnumerable<IRender> renders)
        {
            _renders = renders;
        }

        public void Render(IGrid grid)
        {
            System.Console.Clear();

            System.Console.Write("\x1b[3J");
            System.Console.SetCursorPosition(0, 0);
            var renderedGrid = new Size[grid.Columns, grid.Rows];
                for (int y = 0; y < grid.Rows; y++)
            {
                for (int x = 0; x < grid.Columns; x++)
                {
                    var cell = grid[x, y];
                    if (cell.Component is null)
                    {
                        renderedGrid[x, y] = new Size(0, 0);
                        continue;
                    }

                    var render = _renders
                        .FirstOrDefault(x => x.ApplicableType.IsAssignableFrom(cell.Component.GetType()));

                    if (render is null)
                    {
                        renderedGrid[x, y] = new Size(0, 0);
                        continue;
                    }

                    var window = GetWindow(renderedGrid, cell, x, y);
                    var componentSize = render.Render(cell.Component, window);
                    renderedGrid[x, y] = componentSize;
                }
            }

            var maxHegiht = GetMaxHeigh(renderedGrid);
            System.Console.SetCursorPosition(0, maxHegiht);
        }

        private RenderWindow GetWindow(Size[,] rendered, IGridCell cell, int x, int y)
        {
            switch (cell.Span)
            {
                case CellsSpan.Rows:
                    {
                        var leftPoint = 0;
                        for (int collumn = 0; collumn < x; collumn++)
                        {
                            leftPoint += rendered[collumn, y].Width;
                        }

                        var topPoint = GetMaxHeigh(rendered, y);
                        var widthConstraint = GetMaxWidth(rendered, y);
                        return new RenderWindow(new Point(leftPoint, topPoint), new Size(widthConstraint, 0));
                    }
                default:
                    {
                        var leftPoint = 0;
                        for (int collumn = 0; collumn < x; collumn++)
                        {
                            leftPoint += rendered[collumn, y].Width;
                        }

                        var topPoint = GetMaxHeigh(rendered, y);
                        return new RenderWindow(new Point(leftPoint, topPoint), new Size(0, 0));
                    }
            }
        }

        private int GetMaxWidth(Size[,] rendered, int y)
        {
            var columns = rendered.GetLength(0);
            var result = 0;

            for (int row = 0; row < y; row++)
            {
                var width = 0;
                for (int col = 0; col < columns && rendered[col, row] is not null; col++)
                {
                    width += rendered[col, row].Width;
                }

                result = Math.Max(width, result);
            }

            return result;
        }

        private int GetMaxHeigh(Size[,] rendered, int y)
        {
            var columns = rendered.GetLength(1);
            var result = 0;

            for (int row = 0; row < y; row++)
            {
                for (int col = 0; col < columns && rendered[col, row] is not null; col++)
                {
                    result = Math.Max(rendered[col, row].Height, result);
                }
            }

            return result;
        }

        private int GetMaxHeigh(Size[,] rendered)
        {
            var rows = rendered.GetLength(1);
            var columns = rendered.GetLength(0);
            var result = 0;

            for (int col = 0; col < columns; col++)
            {
                var height = 0;
                for (int row = 0; row < rows && rendered[col, row] is not null; row++)
                {
                    height += rendered[col, row].Height;
                }

                result = Math.Max(height, result);
            }

            return result;
        }
    }
}
