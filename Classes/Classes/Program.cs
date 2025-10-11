using static System.Net.Mime.MediaTypeNames;


namespace Classes;

class Program
{
    static void Main(string[] args)
    {
        Dungeon dungeon = new Dungeon();
        dungeon.ShowRooms();

        //Console.WriteLine("Подготовка к бою");
        //Console.WriteLine("Введите имя бойца:");
        //string name = Console.ReadLine();
        //Console.WriteLine("Введите начальное здоровье бойца (10-100):");
        //if (!int.TryParse(Console.ReadLine(), out int health) || !(health <= 100 && health >= 10))
        //{
        //    Console.WriteLine("Неверный ввод");
        //    Environment.Exit(1);
        //}
        //Console.WriteLine("Введите значение брони шлема от 0, до 1:");
        //if (!float.TryParse(Console.ReadLine(), out float helm_armour) || !(helm_armour <= 1 && helm_armour >= 0))
        //{
        //    Console.WriteLine("Неверный ввод");
        //    Environment.Exit(1);
        //}
        //Console.WriteLine("Введите значение брони кирасы от 0, до 1:");
        //if (!float.TryParse(Console.ReadLine(), out float shell_armour) || !(shell_armour <= 1 && shell_armour >= 0))
        //{
        //    Console.WriteLine("Неверный ввод");
        //    Environment.Exit(1);
        //}
        //Console.WriteLine("Введите значение брони сапог от 0, до 1:");
        //if (!float.TryParse(Console.ReadLine(), out float boots_armour) || !(boots_armour <= 1 && boots_armour >= 0))
        //{
        //    Console.WriteLine("Неверный ввод");
        //    Environment.Exit(1);
        //}
        //Console.WriteLine("Введите имя оружия:");
        //string weapon_name = Console.ReadLine();
        //Console.WriteLine("Укажите минимальный урон оружия (0-20):");
        //if (!int.TryParse(Console.ReadLine(), out int minDamage) || !(minDamage <= 20 && minDamage >= 0))
        //{
        //    Console.WriteLine("Неверный ввод");
        //    Environment.Exit(1);
        //}
        //Console.WriteLine("Укажите максимальный урон оружия (20-40):");
        //if (!int.TryParse(Console.ReadLine(), out int maxDamage) || !(maxDamage <= 40 && maxDamage >= 20))
        //{
        //    Console.WriteLine("Неверный ввод");
        //    Environment.Exit(1);
        //}
        //var unit = new Unit(name, health);
        //var helm = new Helm(helm_armour);
        //var shell = new Shell(shell_armour);
        //var boots = new Boots(boots_armour);
        //var weapon = new Weapon(weapon_name, minDamage, maxDamage);
        //unit.EquipHelm(helm);
        //unit.EquipShell(shell);
        //unit.EquipBoots(boots);
        //Console.WriteLine("Общий показатель брони равен: {0}", unit.Armour);
        //Console.WriteLine("Фактическое значение здоровья равно: {0}", unit.GetRealHealth());

    }
}


