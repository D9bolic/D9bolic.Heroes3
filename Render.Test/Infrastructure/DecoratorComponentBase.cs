using Heroes.Core.Components.LogicalTree;
using Heroes.Core.Utils;
using Heroes.UI.Console.Render;
using Heroes.UI.Console.Render.Infrastructure;

namespace Render.Test.Infrastructure
{

    public abstract class DecoratorComponentBase : IDecoratedComponent
    {
        protected readonly IDecoratedComponent Component;
        private bool _isMounted = false;
        private int _width;
        private int _height;

        protected DecoratorComponentBase(IDecoratedComponent component)
        {
            Component = component;
            Component.DemensionIncreased += OnItemDemensionIncreased;
        }

        protected readonly Debouncer debouncer = new Debouncer();

        public int Width
        {
            get => _width;
            set
            {
                var old = _width;
                _width = value;
                if (_isMounted && value > old)
                {
                    debouncer.Debounce(() => DemensionIncreased?.Invoke(_width, _height), 100);
                }
            }
        }

        public int Height
        {
            get => _height;
            set
            {
                var old = _height;
                _height = value;
                if (_isMounted && value > old)
                {
                    debouncer.Debounce(() => DemensionIncreased?.Invoke(_width, _height), 100);
                }
            }
        }

        public int X { get; set; }

        public int Y { get; set; }

        public Style Style => Component.Style;

        public event DemensionIncreased DemensionIncreased;

        protected abstract void OnItemDemensionIncreased(int width, int height);

        public virtual void Dispose()
        {
            Component.DemensionIncreased -= OnItemDemensionIncreased;
            debouncer.Dispose();
        }

        public virtual void Mount(int xOffset, int yOffset)
        {
            X = xOffset;
            Y = yOffset;
            _isMounted = true;
            Render();
        }

        public virtual void OnUpdate()
        {
            var size = Prerender();
            Width = size.Width;
            Height = size.Height;
            Render();
        }

        public abstract Size Prerender();

        protected abstract void Render();
    }
}
