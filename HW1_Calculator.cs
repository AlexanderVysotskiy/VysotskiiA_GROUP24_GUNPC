internal class HW1_Calculator
{
    private static void Main(string[] args)
    {
        Console.WriteLine("Введите первое число");
        if (!int.TryParse(Console.ReadLine(), out int a))
        {
            Console.WriteLine("Недопустимый ввод");
            return;
        }
        Console.WriteLine("Введите второе число");
        if (!int.TryParse(Console.ReadLine(), out int b))
        {
            Console.WriteLine("Недопустимый ввод");
            return;
        }
        Console.WriteLine(a + b);

        Console.WriteLine("Введите оператор: & | или ^");
        int result;
        string input = Console.ReadLine();
        switch (input)
        {
            case "&":
                result = a & b;
                break;
            case "|":
                result = a | b;
                break;
            case "^":
                result = a ^ b;
                break;
            default:
                Console.WriteLine("Недопустимый ввод");
                return;
        }

        Console.WriteLine($"Результат в десятичной форме: {result}");
        Console.WriteLine($"Результат в двоичной форме: {Convert.ToString(result, 2)}");
        Console.WriteLine($"Результат в шестнадцатиричной форме: {Convert.ToString(result, 16).ToUpper()}");

    }
}