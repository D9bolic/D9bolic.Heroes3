using Heroes.Assets;
using Heroes.Map;
using Heroes.Battle.Units.Army.Attack;
using Heroes.Units.Army;
using Heroes.Units.Effects;

namespace Heroes.Battle.Units.Army;

public interface IAsset
{
    string Id { get; set; };
}

public interface IUnit : IAsset
{
    public string Name { get; set; }

    public int Initiative { get; set; }

    public int HitPoints { get; set; }

    public int DamageMin { get; set; }

    public int DamageMax { get; set; }

    public int Attack { get; set; }

    public int Defence { get; set; }
}

public class Unit: IUnit
{
    public string Id { get; set; };

    public string Name { get; set; }

    public int Initiative { get; set; }

    public int HitPoints { get; set; }

    public int DamageMin { get; set; }

    public int DamageMax { get; set; }

    public int Attack { get; set; }

    public int Defence { get; set; }

}