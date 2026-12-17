using Heroes.Battle.Units.Army;

namespace Heroes.Battle.Test;

public class Griffin : IUnit
{
    public string Id => "Units.Army.Castle:Griffin";

    public string Name => "Griffin";

    public int Initiative => 10;

    public int HitPoints => 15;

    public int DamageMin => 1;

    public int DamageMax => 3;

    public int Attack => 5;

    public int Defence => 10;
}

public class Elf : IUnit
{
    public string Id => "Units.Army.Castle:Elf";

    public string Name => "Elf";

    public int Initiative => 4;

    public int HitPoints => 15;

    public int DamageMin => 1;

    public int DamageMax => 3;

    public int Attack => 5;

    public int Defence => 10;
}
