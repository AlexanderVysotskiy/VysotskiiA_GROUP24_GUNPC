internal class HW3_Cycles
{
    private static void Main(string[] args)
    {
        // Fibonacci
        short f1 = 0;
        short f2 = 1;
        short f3 = 0;
        string fibonacci = f1.ToString() + ", " + f2.ToString();
        for (int i = 0; i < 8; i++)
        {
            f3 = (short)(f1 + f2);
            f1 = f2;
            f2 = f3;
            fibonacci = fibonacci + ", " + f3.ToString();
        }
        Console.WriteLine("Первые 10 чисел Фибоначчи: " + fibonacci);
        //Even
        string evens = "2";
        for (int i = 4; i < 22; i += 2)
        {
            evens = evens + ", " + i.ToString();
        }
        Console.WriteLine("Четные числа между 2 и 20: " + evens);
        //Multiplication Table
        for (int i = 1; i <= 5; i++)
        {
            for (int j = 1; j <= 5; j++)
            {
                Console.Write(i * j + " ");
            }
            Console.WriteLine();
        }
        //Password
        string attempt = "";
        do
        {
            Console.WriteLine("Введите пароль");
            attempt = Console.ReadLine();
        }
        while (attempt != "qwerty");

        Console.WriteLine("Верно");
    }
}