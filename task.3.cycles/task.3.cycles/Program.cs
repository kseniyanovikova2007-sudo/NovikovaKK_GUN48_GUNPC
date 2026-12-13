namespace HomeWork
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Задание 1
            Console.WriteLine("Первые 10 чисел Фибоначчи");
            int a = 0;
            int b = 1;

            for (int i = 0; i < 10; i++)
            {
                Console.WriteLine(a);
                int next = a + b;
                a = b;
                b = next;
            }

            Console.WriteLine();

            // Задание 2
            Console.WriteLine("Чётные числа от 2 до 20");
            for (int i = 2; i <= 20; i += 2)
            {
                Console.WriteLine(i);
            }

            Console.WriteLine();

            // Задание 3
            Console.WriteLine("Таблица умножения от 1 до 5");
            for (int i = 1; i <= 5; i++)
            {
                for (int j = 1; j <= 5; j++)
                {
                    Console.Write($"{i * j}\t");
                }
                Console.WriteLine(); 
            }

            Console.WriteLine();

            // Задание 4
            Console.WriteLine("Проверка пароля");
            string password = "qwerty";
            string userInput;

            do
            {
                Console.Write("Введите пароль: ");
                userInput = Console.ReadLine();
            }
            while (userInput != password);

            Console.WriteLine("Пароль верный! Доступ разрешён.");
        }
    }
}
