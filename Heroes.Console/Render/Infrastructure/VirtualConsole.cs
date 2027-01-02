using Heroes.Core.Components.LogicalTree;
using System.Text;

namespace Heroes.UI.Console.Render;

public class VirtualConsole : IRenderedComponent, IColorEngine
{
    private readonly List<List<IRenderCell>> _buffer = new();

    private int _left;

    private int _top;

    public VirtualConsole(int width = 0, int height = 0) : this(0, 0, new Style())
    {
        if (width < 0 || height < 0)
            throw new ArgumentOutOfRangeException("Must be not negative demensions.");

        EnsureSize(width, height);
    }

    public VirtualConsole(Style style) : this(0, 0, style)
    {
    }

    public VirtualConsole(int width, int height, Style style)
    {
        if (width < 0 || height < 0)
            throw new ArgumentOutOfRangeException("Must be not negative demensions.");

        EnsureSize(width, height);
        Style = style;
    }

    public Style Style { get; init; }

    public int Width { get; private set; }

    public int Height { get; private set; }

    public int CursorTop => _top;

    public int CursorLeft => _left;

    public RgbColor BackgroundColor { get; set; } = RgbColor.Black;

    public RgbColor ForegroundColor { get; set; } = RgbColor.Gray;

    public IRenderCell this[int col, int row]
    {
        get
        {
            if (col < 0 || col >= Width || row < 0 || row >= Height)
                throw new ArgumentOutOfRangeException("Coordinates out of current buffer.");

            return _buffer[row][col];
        }
        set
        {
            if (col < 0 || col >= Width || row < 0 || row >= Height)
                throw new ArgumentOutOfRangeException("Coordinates out of current buffer.");

            _buffer[row][col] = value;
        }
    }

    public void CopyFrom(int left, int top, IRenderedComponent from)
    {
        if (left < 0 || top < 0)
            throw new ArgumentOutOfRangeException("Coordinates must be non negative.");

        _left = left;
        _top = top;

        EnsureSize(_left + from.Width, _top + from.Height);
        for (int h = 0; h < from.Height; h++)
        {
            for (int w = 0; w < from.Width; w++)
            {
                _buffer[top + h][left + w] = from[w, h];
            }
        }
    }

    public void CopyFromWithoutFormating(int left, int top, IRenderedComponent from)
    {
        if (left < 0 || top < 0)
            throw new ArgumentOutOfRangeException("Coordinates must be non negative.");

        _left = left;
        _top = top;

        EnsureSize(_left + from.Width, _top + from.Height);
        for (int h = 0; h < from.Height; h++)
        {
            for (int w = 0; w < from.Width; w++)
            {
                _buffer[top + h][left + w] = new RenderCell(from[w, h].Character, BackgroundColor, ForegroundColor);
            }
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
                _buffer[y].Add(new RenderCell(" ", RgbColor.Black, RgbColor.Gray));
            }
        }
    }

    public List<IRenderedComponent> Children { get; } = new List<IRenderedComponent>();

    public void Render(int OffsetX, int OffsetY)
    {
      /*  var _batchBuilder = new StringBuilder(65536);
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
        }
        ;

        consoleLock.Wait();
        try
        {
            System.Console.Out.Write(_batchBuilder);
        }
        finally
        {
            consoleLock.Release();
        }*/
    }
}