using System;
namespace exercise4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            for(int i = 0; i <= 100; i++)
            {
                if (i % 3 == 0 && i % 4 == 0)
                {
                    Console.Write(i + " ");
                }
            }
        }
    }
}
