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

        public int Rows => _cells.GetLength(0);

        public int Columns => _cells.GetLength(1);

        public IGridCell this[int col, int row]
        {
            get => _cells[row, col];
        }

    }
}
