namespace Classes;

public class Dungeon
{
	private Room[] _rooms;
	public Dungeon()
	{
        _rooms = new Room[]
        {
            new Room(new Unit("A guy with a gun", 100, 5, 15), new Weapon("Gun", new Interval(5, 20))),
            new Room(new Unit("Cat", 90, 3, 12), new Weapon("Claws", new Interval(4, 8))),
            new Room(new Unit("A guy without a gun", 100, 5, 15), new Weapon("no Gun", new Interval(0, 1)))
        };
    }
    public void ShowRooms()
    {
        for (int i = 0; i < _rooms.Length; i++) // поле типа Room[]
        {
            var room = _rooms[i]; // Берёте по индексу
                                 //Выводите на экран вот таким образом! Подробнее об этом в уроке про строки.
            Console.WriteLine("Unit of _rooms" + room.Unit);
            Console.WriteLine("Weapon of _rooms" + room.Weapon);
            Console.WriteLine("—");
        }
    }
}

