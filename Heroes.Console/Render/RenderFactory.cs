using Heroes.Core;

namespace Heroes.UI.Console.Render
{
    internal interface IRenderFactory
    {
        void Render(IComponent component);
    }

    internal class RenderFactory : IRenderFactory
    {
        private readonly IEnumerable<IRender> _renders;

        public RenderFactory(IEnumerable<IRender> renders)
        {
            _renders = renders;
        }

        public void Render(IComponent component)
        {
           var type = component.GetType();
           _renders.FirstOrDefault(x => x.ApplicableType.IsAssignableFrom(type))?.Render(component);
        }
    }

    internal interface IRender
    {
        Type ApplicableType { get; }

        void Render(IComponent component);
    }
}
