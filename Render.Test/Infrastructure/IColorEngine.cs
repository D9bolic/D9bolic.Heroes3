namespace Heroes.UI.Console.Render;

public interface IColorEngine
{
    public RgbColor BackgroundColor { get; set; }

    public RgbColor ForegroundColor { get; set; }
}
