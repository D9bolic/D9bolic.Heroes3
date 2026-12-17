using Heroes.Battle.Units.Army;

namespace Heroes.Battle.Test;

public class Pikeman : IUnit
{
    public string Id => "Units.Army.Castle:Pikeman";

    public string Name => "Pikeman";

    public int Initiative => 10;

    public int HitPoints => 15;

    public int DamageMin => 1;

    public int DamageMax => 3;

    public int Attack => 5;

    public int Defence => 10;
}
