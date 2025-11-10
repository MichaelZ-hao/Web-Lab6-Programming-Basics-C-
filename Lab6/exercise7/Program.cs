using System;
namespace exercise7
{
    internal class Program
    {
        static void Main(string[] args)
        {
        Start:
            while (true)
            {
                try
                {
                    if (!(double.TryParse(Console.ReadLine(), out double a)))
                    {
                        Console.WriteLine("Please enter a number!");
                        goto Start;
                    }
                    if (!(char.TryParse(Console.ReadLine(), out char c)))
                    {
                        Console.WriteLine("Please enter correct operator: + - * / ");
                        goto Start;
                    }
                    else if (!(c == '+' || c == '-' || c == '*' || c == '/'))
                    {
                        Console.WriteLine("Please enter correct operator: + - * / ");
                        goto Start;
                    }
                    if (!(double.TryParse(Console.ReadLine(), out double b)))
                    {
                        Console.WriteLine("Please enter a number!");
                        goto Start;
                    }
                    if (c == '+')
                    {
                        Console.WriteLine(a.ToString() + " + " + b.ToString() + " = " + (a + b));
                    }
                    else if (c == '-')
                    {
                        Console.WriteLine(a.ToString() + " - " + b.ToString() + " = " + (a - b));
                    }
                    else if (c == '*')
                    {
                        Console.WriteLine(a.ToString() + " * " + b.ToString() + " = " + a * b);
                    }
                    else if (c == '/')
                    {
                        if (b == 0)
                        {
                            Console.WriteLine("Erroe:cannot divide by zero!");
                            goto Start;
                        }
                        Console.WriteLine(a.ToString() + " / " + b.ToString() + " = " + (Math.Round((a / b), 2)).ToString());
                    }
                }catch (Exception e){
                    Console.WriteLine("Error: " + e.Message);
                }
                finally
                {
                    Console.WriteLine("-----New Calculation-----");
                }
            }
        }
    }
}
