using Heroes.Core.Components;
using Heroes.Core.Components.List;
using Heroes.Core.Components.LogicalTree;
using Heroes.Core.Components.Menues;
using Heroes.UI.Console.Render.Infrastructure;
using Render.Test.Infrastructure;
using System.Xml.Linq;

namespace Heroes.UI.Console.Render.Common
{
    internal class ListBoxItemRender : IComponentRender
    {
        public Type ApplicableType => typeof(IListBoxItemComponent);

        public IRenderedComponent Render(IComponent component, IEnumerable<IComponentRender> renders)
        {
            var element = (component as IListBoxItemComponent);
            return new ListBoxItemRenderedComponent(element);
        }

        private class ListBoxItemRenderedComponent : ConsoleWriteComponentBase<IListBoxItemComponent>
        {
            public ListBoxItemRenderedComponent(IListBoxItemComponent item) 
                : base(item)
            {
            }

            protected override VirtualConsole PrerenderFactory()
            {
                var console = new VirtualConsole();
                if (!string.IsNullOrEmpty(Component.Caption))
                {
                    console.Write($"{Component.Caption}:");
                    console.SetCursorPosition(0, 1);
                }

                console.Write(Component.Text);

                return console;
            }
        }
    }
}
