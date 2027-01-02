using Heroes.Core.Components.LogicalTree;
using Heroes.Core.Utils;
using Heroes.UI.Console.Render.Infrastructure;
using Render.Test.Infrastructure;
using Render.Test.Utls;
using System.ComponentModel;

namespace Heroes.UI.Console.Render.Decorators
{
    public class VerticalAlligmentDecorator : IDecorator
    {
        private readonly int _expectedHeight;

        public VerticalAlligmentDecorator(int expectedHeight)
        {
            _expectedHeight = expectedHeight;
        }

        public IDecoratedComponent Decorate(IDecoratedComponent renderedComponent)
        {
            return new VerticalAlligmentDecoration(renderedComponent, _expectedHeight);
        }
    }

    public class VerticalAlligmentDecoration : DecoratorComponentBase
    {
        private readonly int _expectedHeight;

        public VerticalAlligmentDecoration(IDecoratedComponent component, int expectedHeight) : base(component)
        {
            _expectedHeight = expectedHeight;
        }

        protected override void OnItemDemensionIncreased(int width, int height)
        {
            Width = Width < width ? width : Width;
            Height = Height < height ? height : Height;
        }

        public override void Dispose()
        {
            debouncer.Dispose();
            Component.DemensionIncreased -= OnItemDemensionIncreased;
        }

        public override void Mount(int xOffset, int yOffset)
        {
            base.Mount(xOffset, yOffset);
            var diff = Height - Component.Height;
            switch (Component.Style.VerticalAlligment)
            {
                case VerticalAlligment.Top:
                    {
                        Component.Mount(xOffset, yOffset);
                        return;
                    }
                case VerticalAlligment.Center:
                    (int quotient, int remainder) = Math.DivRem(diff, 2);
                    Component.Mount(xOffset, yOffset + quotient);
                    return;
                case VerticalAlligment.Down:
                    Component.Mount(xOffset, yOffset + diff);
                    return;
            }
        }

        public override Size Prerender()
        {
            var size = Component.Prerender();
            Width = size.Width;
            Height = _expectedHeight;
            return new Size(size.Width, Height);
        }

        protected override void Render()
        {
        }
    }
}
