using Heroes.Core.Components;
using Heroes.Core.Components.LogicalTree;
namespace Heroes.UI.Console.Render;

internal interface IComponentRender
{
    Type ApplicableType { get; }

    IRenderedComponent Render(IComponent component, Style style, IEnumerable<IComponentRender> renders);
}
