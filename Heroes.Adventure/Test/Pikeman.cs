using Heroes.Battle.Units.Army;
using System.ComponentModel;

namespace Heroes.Battle.Test;

public class Pikeman : IUnit
{
    public string Id => "Units.Army.Castle:Pikeman";

    public string Name => "Pikeman";

    public int Initiative => 5;

    public int HitPoints => 8;

    public int DamageMin => 1;

    public int DamageMax => 5;

    public int Attack => 6;

    public int Defence => 2;

    public bool IsRanger => false;

    public event PropertyChangedEventHandler? PropertyChanged;

    public void Dispose()
    {
    }
}
