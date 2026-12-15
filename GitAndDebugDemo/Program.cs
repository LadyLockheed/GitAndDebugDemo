using System.ComponentModel;

namespace GitAndDebugDemo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int a = 1;
            int b = 2;

            Sum(a, b);
            int[] numbers = Enumerable.Range(1,100).ToArray();

            foreach (var number in numbers)
            {
                int x = number;
                Console.WriteLine(x);
            }

        }

        private static void Sum(int a, int b)
        {
            Console.WriteLine(a + b);
        }
    }
}
