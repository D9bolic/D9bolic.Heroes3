using Heroes.Battle.Units.Army;

namespace Heroes.UI.Console.Render.Assets
{
    internal interface IAssetStore
    {
        IConsoleAsset ResolveAsset(IAsset asset);
    }

    internal class AssetStore : IAssetStore
    {
        private Dictionary<string, IConsoleAsset> _localStore = new Dictionary<string, IConsoleAsset>
        {
            {"Units.Army.Castle:Pikeman", new ConsoleAsset("p", null, null) },
            {"Units.Army.Castle:Griffin", new ConsoleAsset("g", null, null) },
            {"Units.Army.Castle:Elf", new ConsoleAsset("e", null, null) },
            {"Battle.Map.Landscape.Rock", new ConsoleAsset("R", null, RgbColor.Brown) },
            {"Battle.Map.Landscape.Water", new ConsoleAsset("W", null, RgbColor.Blue) },
            {"Battle.Map.Lanscape.Empty", EmptyAsset },
        };

        public IConsoleAsset ResolveAsset(IAsset asset)
        {
            return _localStore.TryGetValue(asset.Id, out var value) ? value : EmptyAsset;
        }

        private static IConsoleAsset EmptyAsset = new ConsoleAsset(" ", null, null);
    }

    public interface IConsoleAsset 
    {
        string Character { get; }
        public RgbColor? BackgroundColor { get; set; }

        public RgbColor? ForegroundColor { get; set; }
    }

    public record struct ConsoleAsset(
        string Character,
        RgbColor? BackgroundColor,
        RgbColor? ForegroundColor) : IConsoleAsset;
}
