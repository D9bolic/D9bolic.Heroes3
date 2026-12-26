using Heroes.Core.Components.LogicalTree;

namespace Heroes.UI.Console.Render.Decorators
{
    public class VerticalAlligmentDecorator : IDecorator
    {
        private readonly int _expectedHeight;

        public VerticalAlligmentDecorator(int expectedHeight)
        {
            _expectedHeight = expectedHeight;
        }

        public IRenderedComponent Decorate(IRenderedComponent renderedComponent)
        {
            if (renderedComponent.Height == _expectedHeight)
            {
                return renderedComponent;
            }

            var diff = _expectedHeight - renderedComponent.Height;
            var console = new VirtualConsole(renderedComponent.Width, _expectedHeight)
            {
                HorizontalAlligment = renderedComponent.HorizontalAlligment,
                VerticalAlligment = renderedComponent.VerticalAlligment,
                Span = renderedComponent.Span,
            };
            switch (renderedComponent.VerticalAlligment)
            {
                case VerticalAlligment.Top:
                    {
                        CopyTo(renderedComponent, console, 0);
                        return console;
                    }
                case VerticalAlligment.Center:
                    (int quotient, int remainder) = Math.DivRem(diff, 2);
                    CopyTo(renderedComponent, console, quotient);
                    return console;
                case VerticalAlligment.Down:
                    CopyTo(renderedComponent, console, diff);
                    return console;
                default:
                    return renderedComponent;
            }
        }

        private void CopyTo(IRenderedComponent from, VirtualConsole to, int initHeight)
        {
            for (int h = 0; h < from.Height; h++)
            {
                for (int w = 0; w < from.Width; w++)
                {
                    to[w, initHeight + h] = from[w, h];
                }
            }
        }
    }
}
