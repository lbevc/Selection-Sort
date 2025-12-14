using System;

namespace Selection
{
    class Program
    {
        static void Main(string[] args)
        {
            int[] array = { 9, 8, 4, 11, 5, 7, 3, 1 };
            DisplayArray(array);
            Selection.Sort(array, 0);
            Console.WriteLine("-------------------");
            DisplayArray(array);
        }

        static void DisplayArray(int[] array)
        {
            foreach (int value in array)
            {
                Console.WriteLine(value);
            }
            Console.WriteLine();
        }
    }
}
