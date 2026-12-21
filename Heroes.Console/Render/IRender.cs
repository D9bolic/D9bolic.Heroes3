using Heroes.Core.Components;
using System.Drawing;

namespace Heroes.UI.Console.Render
{
    internal interface IRender
    {
        Type ApplicableType { get; }

        Size Render(IComponent component, RenderWindow window);
    }

    internal record RenderWindow(Point Initial, Size Constraints);
}
