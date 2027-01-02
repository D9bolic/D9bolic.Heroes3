using Heroes.Core.Components;
using Heroes.Core.Components.Text;
using Heroes.UI.Console.Render.Infrastructure;
using Render.Test.Infrastructure;

namespace Heroes.UI.Console.Render.Common
{
    internal class TextBoxRender : IComponentRender
    {
        public Type ApplicableType => typeof(ITextBoxComponent);

        public IRenderedComponent Render(IComponent component, IEnumerable<IComponentRender> renders)
        {
            var element = (component as ITextBoxComponent);
            return new TextBoxRenderedComponent(element);
        }

        private class TextBoxRenderedComponent : ConsoleWriteComponentBase<ITextBoxComponent>
        {
            public TextBoxRenderedComponent(ITextBoxComponent item)
                : base(item)
            {
            }

            protected override VirtualConsole PrerenderFactory()
            {
                var console = new VirtualConsole();
                console.Write(Component.Text);

                return console;
            }
        }
    }
}
