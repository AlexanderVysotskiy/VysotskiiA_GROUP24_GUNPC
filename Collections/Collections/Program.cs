namespace Collections;

internal class Program
{
    private class ListTask
    {
        private List<string> _list = new List<string>() { "One", "Two", "Three" };

        public void TaskLoop()
        {
            Console.WriteLine("Введите строку (или -exit для выхода):");
            string input = Console.ReadLine();
            if (input == "-exit") return;
            _list.Add(input);

            Console.WriteLine("Текущий список:");
            foreach (var i in _list)
                Console.WriteLine(i);

            Console.WriteLine("Введите ещё одну строку для вставки в середину (или -exit для выхода):");
            input = Console.ReadLine();
            if (input == "-exit") return;

            _list.Insert(_list.Count / 2, input);

            Console.WriteLine("Обновлённый список:");
            foreach (var i in _list)
                Console.WriteLine(i);
        }
    }

    private class DictionaryTask
    {
        private Dictionary<string, int> _students = new Dictionary<string, int>();

        public void TaskLoop()
        {
            while (true)
            {
                Console.WriteLine("Введите имя студента (или -exit для выхода):");
                string name = Console.ReadLine();
                if (name == "-exit") break;

                Console.WriteLine("Введите оценку студента от 2 до 5:");
                int grade;
                while (!(int.TryParse(Console.ReadLine(), out grade) && grade >= 2 && grade <= 5))
                {
                    Console.WriteLine("Ошибка! Введите число от 2 до 5:");
                }

                _students[name] = grade;

                Console.WriteLine("Введите имя студента, чтобы узнать его оценку (или -exit для выхода):");
                string input = Console.ReadLine();
                if (input == "-exit") break;

                if (_students.ContainsKey(input))
                    Console.WriteLine($"{input}: {_students[input]}");
                else
                    Console.WriteLine("Студента с таким именем не существует.");
            }
        }
    }

    private class LinkedListTask
    {
        private class Node
        {
            public string Value;
            public Node Next;
            public Node Prev;

            public Node(string value)
            {
                Value = value;
            }
        }

        private Node head;
        private Node tail;

        public void TaskLoop()
        {
            Console.WriteLine("Введите 6 элементов (или -exit для выхода):");

            int count = 0;
            while (count < 6)
            {
                string input = Console.ReadLine();
                if (input == "-exit") return;
                AddLast(input);
                count++;
            }

            Console.WriteLine("Список в прямом порядке:");
            Node current = head;
            while (current != null)
            {
                Console.WriteLine(current.Value);
                current = current.Next;
            }

            Console.WriteLine("Список в обратном порядке:");
            current = tail;
            while (current != null)
            {
                Console.WriteLine(current.Value);
                current = current.Prev;
            }
        }

        private void AddLast(string value)
        {
            Node newNode = new Node(value);
            if (head == null)
            {
                head = tail = newNode;
            }
            else
            {
                tail.Next = newNode;
                newNode.Prev = tail;
                tail = newNode;
            }
        }
    }

    static void Main(string[] args)
    {
        while (true)
        {
            Console.WriteLine("Введите номер задания (1–3) или (или -exit для выхода):");
            string input = Console.ReadLine();
            if (input == "-exit") break;

            if (!int.TryParse(input, out int task) || task < 1 || task > 3)
            {
                Console.WriteLine("Неверный ввод, попробуйте снова.");
                continue;
            }

            switch (task)
            {
                case 1:
                    new ListTask().TaskLoop();
                    break;
                case 2:
                    new DictionaryTask().TaskLoop();
                    break;
                case 3:
                    new LinkedListTask().TaskLoop();
                    break;
            }

        }
    }
}
