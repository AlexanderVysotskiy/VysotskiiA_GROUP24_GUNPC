
namespace Classes;
public class Interval
{
    public float Min { get; }
    public float Max { get; }
    private Random _random;
    public float Get() {

        return (float)(_random.NextDouble() * (Max - Min) + Min);

    }
    public Interval(int minValue, int maxValue)
	{
        if (minValue > maxValue)
        {
            Console.WriteLine("Некорректные данные: minValue > maxValue, значения поменялись местами");
            (minValue, maxValue) = (maxValue, minValue);
        }
        if (minValue < 0)
        {
            Console.WriteLine("Некорректные данные: minValue < 0, значение поменялось на 0");
            minValue = 0;
        }
        if (maxValue < 0)
        {
            Console.WriteLine("Некорректные данные: maxValue < 0, значение поменялось на 0");
            maxValue = 0;
        }
        if (maxValue == minValue)
        {
            Console.WriteLine("Некорректные данные: minValue = maxValue, значение maxValue увеличено на 10");
            maxValue += 10;
        }

        Min = minValue;
        Max = maxValue;
        _random = new Random();
    }
}

