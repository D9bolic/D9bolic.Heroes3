namespace Heroes.UI.Console.Render;

public interface IRenderCell : IColorEngine
{
    string Character { get; }
}

public readonly record struct RgbColor(byte R, byte G, byte B)
{
    public static readonly RgbColor Black = new(0, 0, 0);
    public static readonly RgbColor White = new(255, 255, 255);
    public static readonly RgbColor Gray = new(128, 128, 128);
    public static readonly RgbColor Red = new(255, 0, 0);
    public static readonly RgbColor Green = new(0, 255, 0);
    public static readonly RgbColor DarkGray = new(169, 169, 169);
    public static readonly RgbColor Brown = new(150, 75, 0);
    public static readonly RgbColor Blue = new(0, 0, 255);
}

public record struct RenderCell(
    string Character,
    RgbColor BackgroundColor,
    RgbColor ForegroundColor) : IRenderCell;
