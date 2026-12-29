using System.ComponentModel;

namespace Heroes.Battle.BattleMap.Mapping.Models
{
    public class Landscape : ILandscape
    {
        public string Id { get; set ; }

        public string Name { get; set; }

        public event PropertyChangedEventHandler? PropertyChanged;

        public void Dispose()
        {
        }
    }

    public class EmptyLanscape : ILandscape
    {
        public string Id => "Battle.Map.Lanscape.Empty";

        public string Name => string.Empty;

        public event PropertyChangedEventHandler? PropertyChanged;

        public void Dispose()
        {
            throw new NotImplementedException();
        }
    }
}
