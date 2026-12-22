using System.Runtime.CompilerServices;

namespace Heroes.Core.Components
{
    public interface IGrid
    {
        public int Rows { get; }

        public int Columns { get; }

        public IGridCell this[int col, int row] { get; }
    }

    public class Grid : IGrid
    {
        private readonly IGridCell[,] _cells;

        public Grid(IGridCell[,] cells)
        {
            _cells = cells;
        }

        public int Rows => _cells.GetRows();

        public int Columns => _cells.GetCollumns();

        public IGridCell this[int col, int row]
        {
            get => _cells[row, col];
        }
    }

    public static class GridExtensions
    {
        public static int GetRows(this IGridCell[,] cells) => cells.GetLength(0);

        public static int GetCollumns(this IGridCell[,] cells) => cells.GetLength(1);
    }
}
