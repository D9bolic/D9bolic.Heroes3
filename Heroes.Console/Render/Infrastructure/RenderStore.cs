using Heroes.Core.Components;
using System.Collections.Concurrent;

namespace Heroes.UI.Console.Render.Infrastructure
{
    internal interface IRenderStore
    {
        IComponentRender GetRender(IComponent component, IEnumerable<IComponentRender> renders);
    }

    internal class RenderStore : IRenderStore
    {
        private readonly ConcurrentDictionary<Type, IComponentRender> RendersCache = new();

        public IComponentRender GetRender(IComponent component, IEnumerable<IComponentRender> renders)
        {
            return RendersCache.GetOrAdd(component.GetType(), type => renders
                            .First(x => x.ApplicableType.IsAssignableFrom(type)));
        }

    }
}
