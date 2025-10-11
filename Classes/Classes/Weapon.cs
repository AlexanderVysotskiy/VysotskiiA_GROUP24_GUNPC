using static System.Net.Mime.MediaTypeNames;

namespace Classes;

public class Weapon
{
	public string Name { get; }
    public int minDamage { get; private set; }
    public int maxDamage { get; private set; }
	public Interval Damage { get; }
	public float Durability { get; }
    public Weapon(string name)
	{
		Name = name;
		Durability = 1f;
	}
    public Weapon(string name, Interval damage) : this(name)
    {
        Damage = damage;
    }
    public Weapon(string name, int minDamage, int maxDamage) : this(name)
    {
        Damage = new Interval(minDamage, maxDamage);
    }
	//public void SetDamageParams(int minDamage, int maxDamage) {
	//	if (minDamage>maxDamage) {
	//		Console.WriteLine($"Warning: minDamage({1}) and maxDamage({2}) params were switched", minDamage, maxDamage);
	//		(minDamage, maxDamage) = (maxDamage, minDamage);

 //       }
	//	if (minDamage < 1)
	//	{
	//		Console.WriteLine($"Warning: minDamage value({1}) was less than 1, was changed to 1", minDamage);
	//		minDamage = 1;

	//	}
 //       if (maxDamage <= 1)
 //       {
 //           Console.WriteLine($"Warning: maxDamage value({1}) was less than 1, was changed to 10",maxDamage);
 //           maxDamage = 10;

 //       }
 //       this.minDamage = minDamage;
 //       this.maxDamage = maxDamage;
 //   }
	public int GetDamage() {
        return (minDamage + maxDamage) / 2;
    }

    public override string ToString()
    {
        return $"Weapon: {Name}, Damage: {Damage.Min}-{Damage.Max}";
    }
}

