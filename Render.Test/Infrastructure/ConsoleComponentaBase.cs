using Heroes.Core.Components;
using Heroes.Core.Components.List;
using Heroes.Core.Utils;
using Heroes.UI.Console.Render;
using Heroes.UI.Console.Render.Infrastructure;
using System;
using System.Collections.Generic;
using System.Text;

namespace Render.Test.Infrastructure
{

    public abstract class ConsoleComponentaBase<TComponent> : IRenderedComponent
        where TComponent : IComponent
    {
        protected readonly TComponent Component;
        private bool _isMounted = false;
        private int _width;
        private int _height;

        protected ConsoleComponentaBase(TComponent component)
        {
            Component = component;
            Component.PropertyChanged += OnComponentUpdate;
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

        public event DemensionIncreased DemensionIncreased;

        public virtual void Dispose()
        {
            Component.PropertyChanged -= OnComponentUpdate;
            debouncer.Dispose();
        }

        public void OnComponentUpdate(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            OnUpdate();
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

        protected virtual void Render()
        {

        }
    }
}
