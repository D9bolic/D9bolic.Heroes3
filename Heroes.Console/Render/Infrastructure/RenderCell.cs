namespace Heroes.UI.Console.Render;

public interface IRenderCell
{
    string Character { get; }

    ConsoleColor BackgroundColor { get; }

    ConsoleColor ForegroundColor { get; }
}

public readonly record struct RenderCell(
    string Character,
    ConsoleColor BackgroundColor,
    ConsoleColor ForegroundColor) : IRenderCell;
