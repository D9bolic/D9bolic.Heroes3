using Heroes.Core.Utils;
using Heroes.UI.Console.Render.Infrastructure;
using Render.Test.Infrastructure;
using Render.Test.Utls;
using System.ComponentModel;

namespace Heroes.UI.Console.Render.Decorators
{

    internal class BorderDecorator : IDecorator
    {
        public const int ExtraDemensions = 2;

        public IDecoratedComponent Decorate(IDecoratedComponent renderedComponent)
        {
            return new BorderDecoration(renderedComponent);
        }

        public class BorderDecoration : DecoratorComponentBase
        {
            protected ResettableLazy<VirtualConsole> console;

            public BorderDecoration(IDecoratedComponent component) : base(component)
            {
                console = new ResettableLazy<VirtualConsole>(PrerenderFactory);
            }

            protected override void OnItemDemensionIncreased(int width, int height)
            {
                Width = width + 2;
                Height = height + 2;
                console.Reset();
            }

            public override void Dispose()
            {
                debouncer.Dispose();
                Component.DemensionIncreased -= OnItemDemensionIncreased;
            }

            protected virtual VirtualConsole PrerenderFactory()
            {
                var console = new VirtualConsole(Component.Width + 2, Component.Height + 2);
                var left = console.Width - 1;
                var top = console.Height - 1;
                console[0, 0] = new RenderCell("┌", RgbColor.Black, RgbColor.Gray);
                console[left, 0] = new RenderCell("┐", RgbColor.Black, RgbColor.Gray);
                console[0, top] = new RenderCell("└", RgbColor.Black, RgbColor.Gray);
                console[left, top] = new RenderCell("┘", RgbColor.Black, RgbColor.Gray);
                for (int i = 1; i < left; i++)
                {
                    console[i, 0] = new RenderCell("─", RgbColor.Black, RgbColor.Gray);
                    console[i, top] = new RenderCell("─", RgbColor.Black, RgbColor.Gray);

                }

                for (int i = 1; i < top; i++)
                {
                    console[0, i] = new RenderCell("│", RgbColor.Black, RgbColor.Gray);
                    console[left, i] = new RenderCell("│", RgbColor.Black, RgbColor.Gray);
                }

                return console;
            }

            public override void Mount(int xOffset, int yOffset)
            {
                console.Value.X = xOffset;
                console.Value.Y = yOffset;
                base.Mount(xOffset, yOffset);
                Component.Mount(xOffset + 1, yOffset + 1);
            }

            public override Size Prerender()
            {
                var size = Component.Prerender();
                Width = size.Width + 2;
                Height = size.Height + 2;
                return new Size(Width, Height);
            }

            protected override void Render()
            {
                console.Value.Render();
            }
        }
    }
}
