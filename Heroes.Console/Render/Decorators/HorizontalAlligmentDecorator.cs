using Heroes.Core.Components.LogicalTree;

namespace Heroes.UI.Console.Render.Decorators
{
    public enum AlligmentDemension
    {
        Absolute,
        Relative,
    }

    public class HorizontalAlligmentDecorator : IDecorator
    {
        private readonly int _expectedWidth;
        private readonly AlligmentDemension demension;

        public HorizontalAlligmentDecorator(int expectedWidth, AlligmentDemension demension = AlligmentDemension.Absolute)
        {
            _expectedWidth = expectedWidth;
            this.demension = demension;
        }

        public IRenderedComponent Decorate(IRenderedComponent renderedComponent)
        {
            var expectedWidth = demension == AlligmentDemension.Absolute ? _expectedWidth : renderedComponent.Width + _expectedWidth;
            if (renderedComponent.Width == expectedWidth)
            {
                return renderedComponent;
            }

            var diff = expectedWidth - renderedComponent.Width;
            var console = new VirtualConsole(expectedWidth, renderedComponent.Height)
            {
                HorizontalAlligment = renderedComponent.HorizontalAlligment,
                VerticalAlligment = renderedComponent.VerticalAlligment,
                Span = renderedComponent.Span,
            };
            switch (renderedComponent.HorizontalAlligment)
            {
                case HorizontalAlligment.Left:
                    {
                        CopyTo(renderedComponent, console, 0);
                        return console;
                    }
                case HorizontalAlligment.Center:
                    (int quotient, int remainder) = Math.DivRem(diff, 2);
                    CopyTo(renderedComponent, console, quotient);
                    return console;
                case HorizontalAlligment.Right:
                    CopyTo(renderedComponent, console, diff);
                    return console;
                default:
                    return renderedComponent;
            }
        }

        private void CopyTo(IRenderedComponent from, VirtualConsole to, int initWidth)
        {
            for (int h = 0; h < from.Height; h++)
            {
                for (int w = 0; w < from.Width; w++)
                {
                    to[initWidth + w, h] = from[w, h];
                }
            }
        }
    }
}
