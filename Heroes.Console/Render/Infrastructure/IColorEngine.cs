namespace Heroes.UI.Console.Render;

public interface IColorEngine
{
    public ConsoleColor BackgroundColor { get; set; }

    public ConsoleColor ForegroundColor { get; set; }
}
