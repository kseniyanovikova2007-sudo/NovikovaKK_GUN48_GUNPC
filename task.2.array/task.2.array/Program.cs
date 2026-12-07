using System;

namespace HomeWork
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Задача А

            // номер 1
            int[] fibonacci = { 0, 1, 1, 2, 3, 5, 8, 13 };

            // номер 2
            string[] months =
            {
                "January", "February", "March", "April",
                "May", "June", "July", "August",
                "September", "October", "November", "December"
            };

            // номер 3
            int[,] matrix =
            {
                { 2, 3, 4 },    // степень 1
                { 4, 9, 16 },   // степень 2
                { 8, 27, 64 }   // степень 3
            };

            // номер 4
            double[][] jaggedArray = new double[3][];
            jaggedArray[0] = new double[] { 1, 2, 3, 4, 5 };
            jaggedArray[1] = new double[] { Math.E, Math.PI };
            jaggedArray[2] = new double[]
            {
                Math.Log10(1),
                Math.Log10(10),
                Math.Log10(100),
                Math.Log10(1000)
            };

            // задача Б

            int[] array = { 1, 2, 3, 4, 5 };
            int[] array2 = { 7, 8, 9, 10, 11, 12, 13 };

            // номер 5
            CopyArrays(array, array2, 3);
            Console.WriteLine("Массив array2 после копирования: " + string.Join(", ", array2));

            // номер 6
            ResizeArray(ref array, array.Length * 2);
            Console.WriteLine("Массив array после изменения размера: " + string.Join(", ", array));
        }

        // вспомогательный метод для номера 5
        static void CopyArrays(int[] source, int[] destination, int length)
        {
            Array.Copy(source, destination, length);
        }

        // Вспомогательный метод для номера 6
        static void ResizeArray(ref int[] targetArray, int newSize)
        {
            Array.Resize(ref targetArray, newSize);
        }
    }
}
