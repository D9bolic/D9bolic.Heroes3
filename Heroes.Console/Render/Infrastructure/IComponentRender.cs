using Heroes.Core.Components;
using System.Drawing;

namespace Heroes.UI.Console.Render;

    internal interface IComponentRender
    {
        Type ApplicableType { get; }

        IRenderGrid Render(IComponent component);
    }


public interface IRenderCell
{
    string Charracter { get; }

    ConsoleColor BackgroundColor { get; }

    ConsoleColor ForegroundColor { get; }
}

public readonly record struct RenderCell(
    string Charracter,
    ConsoleColor BackgroundColor,
    ConsoleColor ForegroundColor) : IRenderCell;

public interface IRenderGrid
{
    public int Height { get; }

    public int Width { get; }

    public IRenderCell this[int col, int row] { get; }
}

public class EmptyGrid : IRenderGrid
{
    public IRenderCell this[int col, int row] => null;

    public int Height => 0;

    public int Width => 0;
}

public interface IColorEngine
{
    public ConsoleColor BackgroundColor { get; set; } 

    public ConsoleColor ForegroundColor { get; set; } 
}

public class VirtualConsole : IRenderGrid, IColorEngine
{
    private readonly List<List<IRenderCell>> _buffer = new();
    private int _left;
    private int _top;

    public VirtualConsole(int width = 0, int height = 0)
    {
        if (width < 0 || height < 0)
            throw new ArgumentOutOfRangeException("Must be not negative demensions.");

        EnsureSize(width, height);
    }

    public int Width { get; private set; }

    public int Height { get; private set; }

    public int CursorTop => _top;

    public int CursorLeft => _left;

    public ConsoleColor BackgroundColor { get; set; } = ConsoleColor.Black;

    public ConsoleColor ForegroundColor { get; set; } = ConsoleColor.Gray;


    public IRenderCell this[int col, int row]
    {
        get
        {
            if (col < 0 || col >= Width || row < 0 || row >= Height)
                throw new ArgumentOutOfRangeException("Coordinates out of current buffer.");

            return _buffer[row][col];
        }
    }


    public void SetCursorPosition(int left, int top)
    {
        if (left < 0 || top < 0)
            throw new ArgumentOutOfRangeException("Coordinates must be non negative.");

        _left = left;
        _top = top;

        EnsureSize(_left + 1, _top + 1);
    }

    public void Write(string text)
    {
        foreach (char c in text)
        {
            EnsureSize(_left + 1, _top + 1);

            _buffer[_top][_left] = new RenderCell(c.ToString(), BackgroundColor, ForegroundColor);
            _left++;
        }
    }

    private void EnsureSize(int requiredWidth, int requiredHeight)
    {
        if (requiredWidth > Width)
            Width = requiredWidth;

        if (requiredHeight > Height)
            Height = requiredHeight;

        while (_buffer.Count < Height)
        {
            _buffer.Add(new List<IRenderCell>());
        }

        for (int y = 0; y < _buffer.Count; y++)
        {
            while (_buffer[y].Count < Width)
            {
                _buffer[y].Add(new RenderCell(" ", ConsoleColor.Black, ConsoleColor.Gray));
            }
        }
    }
}