namespace Classes;

public class Helm
{
    public string Name { get; }
    public float Armour { get; set; }
    public Helm(string name = "Helm")
    {
        Name = name;
    }
    public Helm(float armour,string name = "Helm") : this(name)
    {
        if (armour >= 0 && armour <= 1)
        {
            Armour = armour;
        }
        else
        {
            Armour = (float)Math.Round(armour, 2);
        }
    }
}
public class Shell
{
    public string Name { get; }
    public float Armour { get; set; }
    public Shell(string name = "Shell")
    {
        Name = name;
    }
    public Shell(float armour, string name = "Shell") : this(name)
    {
        if (armour >= 0 && armour <= 1)
        {
            Armour = armour;
        }
        else
        {
            Armour = (float)Math.Round(armour, 2);
        }
    }
}
public class Boots
{
    public string Name { get; }
    public float Armour { get; set; }
    public Boots(string name = "Boots")
    {
        Name = name;
    }
    public Boots(float armour, string name = "Boots") : this(name)
    {
        if (armour >= 0 && armour <= 1)
        {
            Armour = armour;
        }
        else
        {
            Armour = (float)Math.Round(armour, 2);
        }
    }
}

