using System;

namespace Week3Workshop
{
    class Program
    {
        static void Main()
        {
            Operators op = new Operators();

            op.Add(10, 5);
            op.Subtract(20, 8);
            op.Multiply(4, 6);
            op.Divide(18, 3);

            Console.Write("\nEnter a number to check if it's Odd or Even: ");
            int num = Convert.ToInt32(Console.ReadLine());
            op.OddEvenFinder(num);

            Console.WriteLine("\nAll Operator methods executed successfully.");
        }
    }
}