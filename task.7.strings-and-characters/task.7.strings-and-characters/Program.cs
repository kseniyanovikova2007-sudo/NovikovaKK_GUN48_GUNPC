using System;
using System.Text;

namespace HomeWork
{
    internal class Program
    {
        public static string ConcatenateStrings(string firstString, string secondString)
        {
            return firstString + secondString;
        }

        public static string GreetUser(string name, int age)
        {
            return $"Hello, {name}!\nYou are {age} years old.";
        }

        public static string GetStringInfo(string input)
        {
            int length = input.Length;
            string upper = input.ToUpper();
            string lower = input.ToLower();

            return $"Количество символов: {length}\nВерхний регистр: {upper}\nНижний регистр: {lower}";
        }

        public static string GetFirstFiveChars(string input)
        {
            if (input.Length <= 5)
            {
                return input;
            }
            return input.Substring(0, 5);
        }

        public static StringBuilder BuildSentence(string[] words)
        {
            StringBuilder sb = new StringBuilder();

            for (int i = 0; i < words.Length; i++)
            {
                sb.Append(words[i]);

                if (i < words.Length - 1)
                {
                    sb.Append(" ");
                }
            }

            return sb;
        }

        public static string ReplaceWords(string inputString, string wordToReplace, string replacementWord)
        {
            return inputString.Replace(wordToReplace, replacementWord);
        }

        static void Main(string[] args)
        {
            // Задание 1
            string res1 = ConcatenateStrings("Привет, ", "мир!");
            Console.WriteLine(res1);
            Console.WriteLine();

            // Задание 2
            string res2 = GreetUser("Алексей", 25);
            Console.WriteLine(res2);
            Console.WriteLine();

            // Задание 3
            string res3 = GetStringInfo("CSharp Programming");
            Console.WriteLine(res3);
            Console.WriteLine();

            // Задание 4
            string res4 = GetFirstFiveChars("Программирование");
            Console.WriteLine(res4);
            Console.WriteLine();

            // Задание 5
            string[] wordsArray = { "Изучаем", "язык", "C#", "на", "практике." };
            StringBuilder res5 = BuildSentence(wordsArray);
            Console.WriteLine(res5.ToString());
            Console.WriteLine();

            // Задание 6
            string res6 = ReplaceWords("Hello world, wonderful world", "world", "universe");
            Console.WriteLine(res6);
        }
    }
}

