namespace Heroes.UI.Console.Render;

public interface IRenderCell
{
    string Character { get; }

    RgbColor BackgroundColor { get; }

    RgbColor ForegroundColor { get; }
}

public readonly record struct RgbColor(byte R, byte G, byte B)
{
    public static readonly RgbColor Black = new(0, 0, 0);
    public static readonly RgbColor White = new(255, 255, 255);
}

public readonly record struct RenderCell(
    string Character,
    RgbColor BackgroundColor,
    RgbColor ForegroundColor) : IRenderCell;
