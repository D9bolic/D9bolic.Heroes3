using Heroes.Battle.Units.Army;
using System.ComponentModel;

namespace Heroes.Battle.Test;

public class Griffin : IUnit
{
    public string Id => "Units.Army.Castle:Griffin";

    public string Name => "Griffin";

    public int Initiative => 10;

    public int HitPoints => 5;

    public int DamageMin => 1;

    public int DamageMax => 5;

    public int Attack => 10;

    public int Defence => 10;

    public bool IsRanger => false;

    public event PropertyChangedEventHandler? PropertyChanged;

    public void Dispose()
    {
    }
}

public class Elf : IUnit
{
    public string Id => "Units.Army.Castle:Elf";

    public string Name => "Elf";

    public int Initiative => 4;

    public int HitPoints => 5;

    public int DamageMin => 1;

    public int DamageMax => 2;

    public int Attack => 3;

    public int Defence => 7;

    public bool IsRanger => true;

    public event PropertyChangedEventHandler? PropertyChanged;

    public void Dispose()
    {
    }
}
