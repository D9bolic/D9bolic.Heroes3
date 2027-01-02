using Heroes.Core.Components;
using Heroes.Core.Components.List;
using Heroes.Core.Components.LogicalTree;
using Heroes.Core.Components.Menues;
using Heroes.UI.Console.Render.Infrastructure;
using Render.Test.Infrastructure;
using Render.Test.Utls;

namespace Heroes.UI.Console.Render.Common
{
    internal class ListBoxRender : IComponentRender
    {
        private readonly IRenderStore _renderStore;

        public ListBoxRender(IRenderStore renderStore)
        {
            _renderStore = renderStore;
        }

        public Type ApplicableType => typeof(IListBoxComponent);

        public IRenderedComponent Render(IComponent component, IEnumerable<IComponentRender> renders)
        {
            var listBox = component as IListBoxComponent;
            return new ListBoxRenderedComponent(listBox, _renderStore, renders);
        }

        private class ListBoxRenderedComponent : ConsoleComponentaBase<IListBoxComponent>
        {
            private readonly IRenderStore renderStore;
            private readonly IEnumerable<IComponentRender> renders;

            private ResettableLazy<List<IRenderedComponent>> Children;

            public ListBoxRenderedComponent(IListBoxComponent component, IRenderStore _renderStore, IEnumerable<IComponentRender> renders)
                : base(component)
            {
                renderStore = _renderStore;
                this.renders = renders;
                Children = new ResettableLazy<List<IRenderedComponent>>(CalculateItems);
            }

            private void OnItemDemensionIncreased(int width, int height)
            {
                CalculateSize();
            }

            public override Size Prerender()
            {
                return CalculateSize();
            }

            public override void OnUpdate()
            {
                foreach (var item in Children.Value)
                {
                    item.Dispose();
                    item.DemensionIncreased -= OnItemDemensionIncreased;
                }

                Children.Reset();
                base.OnUpdate();
            }

            protected override void Render()
            {
                var width = 0;
                var hight = 0;
                foreach (var item in Children.Value)
                {
                    if (Component.Direction == RenderDirection.Horizontal)
                    {
                        item.Mount(X + width, Y);
                        width += item.Width + 1;
                    }
                    else
                    {
                        item.Mount(X, Y + hight);
                        hight += item.Height;
                    }
                }
            }

            public override void Dispose()
            {
                base.Dispose();
                foreach (var item in Children.Value)
                {
                    item.Dispose();
                    item.DemensionIncreased -= OnItemDemensionIncreased;
                }
            }

            private Size CalculateSize()
            {
                var width = 0;
                var height = Component.Direction == RenderDirection.Horizontal ? 1 : 0;
                foreach (var item in Children.Value)
                {
                    if (Component.Direction == RenderDirection.Horizontal)
                    {
                        width += item.Width;
                        width++;
                    }
                    else
                    {
                        width = Math.Max(width, item.Width);
                        height += item.Height;
                    }
                }

                Width = width;
                Height = height;
                return new Size(width, height);
            }

            private List<IRenderedComponent> CalculateItems()
            {
                var result = new List<IRenderedComponent>();

                foreach (var item in Component.Items)
                {
                    var render = renderStore.GetRender(item, renders);
                    var renderedItem = render.Render(item, renders);
                    renderedItem.Prerender();
                    renderedItem.DemensionIncreased += OnItemDemensionIncreased;
                    result.Add(renderedItem);
                }

                return result;
            }
        }
    }
}
