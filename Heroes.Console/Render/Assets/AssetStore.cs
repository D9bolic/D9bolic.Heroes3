using Heroes.Battle.Units.Army;
using System;
using System.Collections.Generic;
using System.Text;

namespace Heroes.UI.Console.Render.Assets
{
    internal interface IAssetStore
    {
        string ResolveAsset(IAsset asset);
    }

    internal class AssetStore : IAssetStore
    {
        private Dictionary<string, string> _localStore = new Dictionary<string, string>
        {
            {"Units.Army.Castle:Pikeman", "p" },
            {"Units.Army.Castle:Griffin", "g" },
            {"Units.Army.Castle:Elf", "e" },
            {"Battle.Map.Landscape.Rock", "R" },
        };

        public string ResolveAsset(IAsset asset)
        {
            return _localStore.TryGetValue(asset.Id, out var value) ? value : " ";
        }
    }
}
