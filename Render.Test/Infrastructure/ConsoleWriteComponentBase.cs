using Heroes.Core.Components;
using Heroes.UI.Console.Render;
using Heroes.UI.Console.Render.Infrastructure;
using Render.Test.Utls;

namespace Render.Test.Infrastructure
{
    public abstract class ConsoleWriteComponentBase<TComponent> : ConsoleComponentaBase<TComponent>
        where TComponent : IComponent
    {
        protected ResettableLazy<VirtualConsole> console;

        public bool IsPrerendered = true;

        protected ConsoleWriteComponentBase(TComponent component)
            : base(component)
        {
            console = new ResettableLazy<VirtualConsole>(PrerenderFactory);
        }

        protected abstract VirtualConsole PrerenderFactory();

        public override void Mount(int xOffset, int yOffset)
        {
            console.Value.X = xOffset;
            console.Value.Y = yOffset;
            base.Mount(xOffset, yOffset);
        }

        protected override void Render()
        {
            console.Value.Reset();
            console.Value.X = X;
            console.Value.Y = Y;
            console.Value.Render();
        }

        public override void OnUpdate()
        {
            console.Reset();
            base.OnUpdate();
        }


        public override void Dispose()
        {
            console.Value.Dispose();
            base.Dispose();
        }

        public override Size Prerender()
        {
            Width = console.Value.Width; 
            Height = console.Value.Height;
            return new Size(Width, Height);
        }
    }
}
