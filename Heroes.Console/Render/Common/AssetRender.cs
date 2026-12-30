using Heroes.Battle.Units.Army;
using Heroes.Core.Components;
using Heroes.Core.Components.LogicalTree;
using Heroes.UI.Console.Render.Assets;

namespace Heroes.UI.Console.Render.Common
{
    internal class AssetRender : IComponentRender
    {
        private readonly IAssetStore assetStore;

        public AssetRender(IAssetStore assetStore)
        {
            this.assetStore = assetStore;
        }

        public Type ApplicableType => typeof(IAsset);

        public IRenderedComponent Render(IComponent component, Style style, IEnumerable<IComponentRender> renders)
        {
            var asset = component as IAsset;
            var console = new VirtualConsole(style);
            if (asset is not null)
            {
                var consoleAsset = assetStore.ResolveAsset(asset!);
                console.ForegroundColor = consoleAsset.ForegroundColor ?? console.ForegroundColor;
                console.BackgroundColor = consoleAsset.BackgroundColor ?? console.BackgroundColor;
                console.Write(consoleAsset.Character);
            }
            else
            {
                console.Write(" ");
            }

            return console;
        }
    }
}
