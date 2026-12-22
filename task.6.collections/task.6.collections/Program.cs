using System;
using System.Collections.Generic;

namespace HomeWork
{
    internal class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                Console.WriteLine("\nВведите 1, 2 или 3 для проверки соответствующего задания (или '0' для выхода из программы):");
                string input = Console.ReadLine();

                if (input == "0")
                {
                    break;
                }

                if (int.TryParse(input, out int task))
                {
                    switch (task)
                    {
                        case 1:
                            CheckTaskFirst();
                            break;
                        case 2:
                            CheckTaskSecond();
                            break;
                        case 3:
                            CheckTaskThird();
                            break;
                        default:
                            Console.WriteLine("Неверный номер задачи. Выберите 1, 2 или 3.");
                            break;
                    }
                }
                else
                {
                    Console.WriteLine("Ошибка ввода. Введите число.");
                }
            }
        }

        private static void CheckTaskFirst()
        {
            var listTask = new ListTask();
            listTask.TaskLoop();
        }

        private static void CheckTaskSecond()
        {
            var dictionaryTask = new DictionaryTask();
            dictionaryTask.TaskLoop();
        }

        private static void CheckTaskThird()
        {
            var linkedListTask = new LinkedListTask();
            linkedListTask.TaskLoop();
        }

        // Задание 1
        private class ListTask
        {
            private readonly List<string> _listOfStrings = new List<string> { "Яблоко", "Банан", "Апельсин", "Груша" };

            public void TaskLoop()
            {
                Console.WriteLine("\n--- Задание 1: Список строк ---");
                Console.WriteLine("Для выхода в главное меню введите '-exit' на любом этапе.");

                while (true)
                {
                    Console.WriteLine("\nТекущий список:");
                    PrintList();

                    Console.Write("Введите новую строку для добавления в конец списка: ");
                    string firstInput = Console.ReadLine();
                    if (firstInput == "-exit") break;

                    _listOfStrings.Add(firstInput);
                    Console.WriteLine("Обновленный список:");
                    PrintList();

                    Console.Write("Введите ещё одну строку для добавления в середину списка: ");
                    string secondInput = Console.ReadLine();
                    if (secondInput == "-exit") break;

                    int middleIndex = _listOfStrings.Count / 2;
                    _listOfStrings.Insert(middleIndex, secondInput);

                    Console.WriteLine("Итоговый список:");
                    PrintList();
                }
            }

            private void PrintList()
            {
                Console.WriteLine(string.Join(", ", _listOfStrings));
            }
        }

        // Задание 2
        private class DictionaryTask
        {
            private readonly Dictionary<string, double> _studentGrades = new Dictionary<string, double>();

            public void TaskLoop()
            {
                Console.WriteLine("\n--- Задание 2: Словарь оценок студентов ---");
                Console.WriteLine("Для выхода в главное меню введите '-exit' на любом этапе.");

                while (true)
                {
                    Console.Write("\nВведите имя студента для добавления: ");
                    string name = Console.ReadLine();
                    if (name == "-exit") break;

                    if (string.IsNullOrWhiteSpace(name))
                    {
                        Console.WriteLine("Имя не может быть пустым.");
                        continue;
                    }

                    double grade;
                    while (true)
                    {
                        Console.Write($"Введите среднюю оценку для {name} (от 2 до 5): ");
                        string gradeInput = Console.ReadLine();
                        if (gradeInput == "-exit") return;

                        // Заменяем точку на запятую на случай разной локали для дробных чисел
                        if (double.TryParse(gradeInput.Replace('.', ','), out grade) && grade >= 2 && grade <= 5)
                        {
                            break;
                        }
                        Console.WriteLine("Некорректная оценка! Введите число от 2 до 5.");
                    }

                    _studentGrades[name] = grade;
                    Console.WriteLine($"Запись сохранена: {name} — {grade}");

                    Console.Write("\nВведите имя студента для поиска его оценки: ");
                    string searchName = Console.ReadLine();
                    if (searchName == "-exit") break;

                    if (_studentGrades.TryGetValue(searchName, out double foundGrade))
                    {
                        Console.WriteLine($"Оценка студента {searchName}: {foundGrade}");
                    }
                    else
                    {
                        Console.WriteLine("Студента с таким именем не существует.");
                    }
                }
            }
        }

        // Задание 3
        private class LinkedListTask
        {
            private class Node
            {
                public string Data { get; set; }
                public Node Next { get; set; }
                public Node Prev { get; set; }

                public Node(string data)
                {
                    Data = data;
                }
            }

            private Node _head;
            private Node _tail;

            public void TaskLoop()
            {
                Console.WriteLine("\n--- Задание 3: Двусвязный список ---");
                Console.WriteLine("Для выхода в главное меню введите '-exit' на любом этапе.");

                while (true)
                {
                    _head = null;
                    _tail = null;

                    int count;
                    while (true)
                    {
                        Console.Write("\nСколько элементов вы хотите добавить (от 3 до 6)? ");
                        string countInput = Console.ReadLine();
                        if (countInput == "-exit") return;

                        if (int.TryParse(countInput, out count) && count >= 3 && count <= 6)
                        {
                            break;
                        }
                        Console.WriteLine("Ошибка! Введите целое число от 3 до 6.");
                    }

                    for (int i = 0; i < count; i++)
                    {
                        Console.Write($"Введите элемент #{i + 1}: ");
                        string value = Console.ReadLine();
                        if (value == "-exit") return;

                        AddLast(value);
                    }

                    Console.WriteLine("\nСписок в прямом порядке:");
                    PrintForward();

                    Console.WriteLine("Список в обратном порядке:");
                    PrintBackward();
                }
            }

            private void AddLast(string data)
            {
                Node newNode = new Node(data);
                if (_head == null)
                {
                    _head = newNode;
                    _tail = newNode;
                }
                else
                {
                    _tail.Next = newNode;
                    newNode.Prev = _tail;
                    _tail = newNode;
                }
            }

            private void PrintForward()
            {
                Node current = _head;
                while (current != null)
                {
                    Console.Write(current.Data + (current.Next != null ? " <-> " : ""));
                    current = current.Next;
                }
                Console.WriteLine();
            }

            private void PrintBackward()
            {
                Node current = _tail;
                while (current != null)
                {
                    Console.Write(current.Data + (current.Prev != null ? " <-> " : ""));
                    current = current.Prev;
                }
                Console.WriteLine();
            }
        }
    }
}
