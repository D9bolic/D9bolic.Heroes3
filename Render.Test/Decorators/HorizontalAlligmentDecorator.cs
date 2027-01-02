using Heroes.Core.Components.LogicalTree;
using Heroes.Core.Utils;
using Heroes.UI.Console.Render.Infrastructure;
using Render.Test.Infrastructure;
using System.ComponentModel;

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

        public IDecoratedComponent Decorate(IDecoratedComponent renderedComponent)
        {
            return new HorizontalAlligmentDecoration(renderedComponent, _expectedWidth, demension);
        }

        public class HorizontalAlligmentDecoration : DecoratorComponentBase
        {
            private readonly int _expectedWidth;
            private readonly AlligmentDemension demension;

            public HorizontalAlligmentDecoration(IDecoratedComponent component, int expectedWidth, AlligmentDemension demension)
                : base(component)
            {
                _expectedWidth = expectedWidth;
                this.demension = demension;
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

                var diff = Width - Component.Width;
                switch (Component.Style.HorizontalAlligment)
                {
                    case HorizontalAlligment.Left:
                        {
                            Component.Mount(xOffset, yOffset);
                            return;
                        }
                    case HorizontalAlligment.Center:
                        (int quotient, int remainder) = Math.DivRem(diff, 2);
                        Component.Mount(xOffset + quotient, yOffset);
                        return;
                    case HorizontalAlligment.Right:
                        Component.Mount(xOffset + diff, yOffset);
                        return;
                }
            }

            public override Size Prerender()
            {
                var size = Component.Prerender();
                var expectedWidth = demension == AlligmentDemension.Absolute ? _expectedWidth : size.Width + _expectedWidth;
                Width = expectedWidth;
                Height = size.Height;
                return new Size(Width, Height);
            }

            protected override void Render()
            {
            }
        }
    }
}
