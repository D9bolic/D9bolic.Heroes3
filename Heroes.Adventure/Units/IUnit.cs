
using Heroes.Core.Components;
using Heroes.Core.Logic;

namespace Heroes.Battle.Units.Army;

public interface IAsset : IComponent
{
    string Id { get; }
}

public interface IUnit : IAsset
{
    public string Name { get;}

    public int Initiative { get; }

    public int HitPoints { get; }

    public int DamageMin { get; }

    public int DamageMax { get; }

    public int Attack { get; }

    public int Defence { get; }

    bool IsRanger { get; }
}

public class Unit: NotifierBase<IUnit>, IUnit
{
    public string Id { get; set; }

    public string Name { get; set; }

    public int Initiative { get; set; }

    public int HitPoints { get; set; }

    public int DamageMin { get; set; }

    public int DamageMax { get; set; }

    public int Attack { get; set; }

    public int Defence { get; set; }

    public bool IsRanger { get; set; }

}