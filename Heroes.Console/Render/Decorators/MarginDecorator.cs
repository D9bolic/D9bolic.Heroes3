using Heroes.Core.Components;
using System.Drawing;

namespace Heroes.UI.Console.Render.Decorators
{/*
    internal class MarginDecorator : IDecorator
    {
        private readonly IComponentRender render;

        public MarginDecorator(IComponentRender render)
        {
            this.render = render;
        }
        public Type ApplicableType => render.ApplicableType;

        public Size Render(IComponent component, RenderWindow window)
        {
            var initial = new Point(window.Initial.X + 1, window.Initial.Y + 1);
            var size = render.Render(component, new RenderWindow(initial, window.Constraints));
            return new Size(size.Width + 2, size.Height + 2);
        }
    }*/
}
