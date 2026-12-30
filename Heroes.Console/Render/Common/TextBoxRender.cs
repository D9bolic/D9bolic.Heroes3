using Heroes.Core.Components;
using Heroes.Core.Components.LogicalTree;
using Heroes.Core.Components.Text;

namespace Heroes.UI.Console.Render.Common
{
    internal class TextBoxRender : IComponentRender
    {

        public Type ApplicableType => typeof(ITextBoxComponent);

        public IRenderedComponent Render(IComponent component, Style style, IEnumerable<IComponentRender> renders)
        {
            var element = (component as ITextBoxComponent);
            var console = new VirtualConsole(style);

            console.Write(element.Text);

            return console;
        }
    }
}
