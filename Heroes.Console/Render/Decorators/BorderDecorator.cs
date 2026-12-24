using System;
using System.Collections.Generic;
using System.Drawing;
using System.Reflection;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace Heroes.UI.Console.Render.Decorators
{
    
    internal class BorderDecorator : ConsoleRenderBase, IDecorator
    {
        public const int ExtraRows = 2;

        public IRenderedComponent Decorate(IRenderedComponent renderedComponent)
        {
            var console = new VirtualConsole(renderedComponent.Width + ExtraRows, renderedComponent.Height + 2)
            {
                HorizontalAlligment = renderedComponent.HorizontalAlligment,
                VerticalAlligment = renderedComponent.VerticalAlligment,
                Span = renderedComponent.Span,
            };

            CopyTo(renderedComponent, console);
            var left = console.Width - 1;
            var top = console.Height - 1;

            console[0, 0] = new RenderCell("┌", ConsoleColor.Black, ConsoleColor.Gray);
            console[left, 0] = new RenderCell("┐", ConsoleColor.Black, ConsoleColor.Gray);
            console[0, top] = new RenderCell("└", ConsoleColor.Black, ConsoleColor.Gray);
            console[left, top] = new RenderCell("┘", ConsoleColor.Black, ConsoleColor.Gray);
            for (int i = 1; i < left; i++)
            {
                console[i, 0] = new RenderCell("-", ConsoleColor.Black, ConsoleColor.Gray);
                console[i, top] = new RenderCell("-", ConsoleColor.Black, ConsoleColor.Gray);

            }

            for (int i = 1; i < top; i++)
            {
                console[0, i] = new RenderCell("|", ConsoleColor.Black, ConsoleColor.Gray);
                console[left, i] = new RenderCell("|", ConsoleColor.Black, ConsoleColor.Gray);
            }

            return console;
        }

        private void CopyTo(IRenderedComponent from, VirtualConsole to)
        {
            for (int h = 0; h < from.Height; h++)
            {
                for (int w = 0; w < from.Width; w++)
                {
                    to[w + 1, h + 1] = from[w, h];
                }
            }
        }
    }
}
