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
	public int Damage;
    public float Armour => _armour;
    public Unit(float health) : this("Unknown Unit", health) {}
    public Unit(string name, float health)
    {
        Name = name;
        _health = health;
		Damage = 5;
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
}


