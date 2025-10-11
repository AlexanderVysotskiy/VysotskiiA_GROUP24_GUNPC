namespace Classes;

public class Unit
{
    private float _health;
    private float _armour;
    public Helm _helm;
    public Shell _shell;
    public Boots _boots;
    public string Name { get; }
    public float Health => _health;
    public Interval Damage { get; }
    public float Armour => _armour;
    public Unit(float health, int minDamage, int maxDamage) : this("Unknown Unit", health, minDamage, maxDamage) {}
    public Unit(string name, float health, int minDamage, int maxDamage)
    {
        Name = name;
        _health = health;
        Damage = new Interval(minDamage, maxDamage);
        _armour = 0.6f;

    }

    public float GetRealHealth() => Health * (1f + Armour);
	public bool SetDamage(float value)
	{
        _health = Health - value * Armour;
        return (Health <= 0f);
	}

    public void EquipHelm(Helm helm)
    {
        _helm = helm;
        _armour += helm.Armour;
    }
    public void EquipShell(Shell shell)
    {
        _shell = shell;
        _armour += shell.Armour;
    }
    public void EquipBoots(Boots boots)
    {
        _boots = boots;
        _armour += boots.Armour;
    }

    public override string ToString()
    {
        return $"Unit: {Name}, Health: {Health}, Armour: {Armour}";
    }
}


