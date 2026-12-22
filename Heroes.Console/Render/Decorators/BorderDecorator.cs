using Heroes.Core.Components;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Reflection;
using System.Text;

namespace Heroes.UI.Console.Render.Decorators
{
    internal interface IDecorator : IComponentRender
    {

    }

    internal class BorderDecorator : ConsoleRenderBase, IDecorator
    {
        private readonly IComponentRender render;

        public BorderDecorator(IComponentRender render)
        {
            this.render = render;
        }

        public Type ApplicableType => render.ApplicableType;

        public Size Render(IComponent component, RenderWindow window)
        {
            var initial = new Point(window.Initial.X + 1, window.Initial.Y + 1);
            var x = window.Initial.X;
            var y = window.Initial.Y;

            var size = render.Render(component, new RenderWindow(initial, window.Constraints));
            var height = size.Height + 2;
            var width = size.Width;

            System.Console.SetCursorPosition(x, y);
            System.Console.Write("┌" + new string('─', width) + "┐");
            System.Console.SetCursorPosition(x, y + height - 1);
            System.Console.Write("└" + new string('─', width) + "┘");

            for (int i = 1; i < size.Height + 1; i++)
            {
                System.Console.SetCursorPosition(x, y + i);
                System.Console.Write("│");

                System.Console.SetCursorPosition(x + width + 1, y + i);
                System.Console.Write("│");
            }
            
            return new Size(size.Width + 2, size.Height + 2);
        }
    }
}
