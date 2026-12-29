using Heroes.Battle.BattleMap;
using Heroes.Core.Components;
using Heroes.Core.Components.LogicalTree;
using Heroes.Core.Components.Menues;
using System.Xml.Linq;

namespace Heroes.UI.Console.Render.Common
{
    internal class ListBoxRender : IComponentRender
    {
        private readonly IRenderStore _renderStore;

        public ListBoxRender(IRenderStore renderStore)
        {
            _renderStore = renderStore;
        }

        public Type ApplicableType => typeof(IListBoxComponent);

        public IRenderedComponent Render(IComponent component, Style style, IEnumerable<IComponentRender> renders)
        {
            var listBox = component as IListBoxComponent;
            var items = listBox.Items;
            var console = new VirtualConsole(style);
            foreach (var item in items)
            {
                var render = _renderStore.GetRender(item, renders);
                var renderedItem = render.Render(item, style, renders);
                if (listBox.Direction == RenderDirection.Horizontal)
                {
                    console.CopyFrom(console.Width, 0, renderedItem);
                }
                else
                {
                    console.CopyFrom(0, console.Height, renderedItem);
                }
            }

            return console;
        }
    }

    internal class ListBoxItemRender : IComponentRender
    {

        public Type ApplicableType => typeof(IListBoxItem);

        public IRenderedComponent Render(IComponent component, Style style, IEnumerable<IComponentRender> renders)
        {
            var element = (component as IListBoxItem);
            var console = new VirtualConsole(style);

            console.Write($"{element.Caption}:");
            console.SetCursorPosition(0, 1);
            console.Write(element.Text);

            return console;
        }
    }
}
