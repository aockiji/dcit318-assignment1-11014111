using System;
class Program
{
    static void Main()
    {
        while (true)
        {
            Console.Write("Enter your age or enter 'N' to exit: ");
            string input = Console.ReadLine();
            if (input == "N" || input == "n")
            {
                return;
            }
            if (!int.TryParse(input, out int age))
            {
                Console.WriteLine("Please enter a valid age");
                Console.WriteLine();
                continue;
            }
            if (age < 0)
            {
                Console.WriteLine("Please enter an age greater than or equal to 0");
                Console.WriteLine();
                continue;
            }
            if (age > 150)
            {
                Console.WriteLine("Please enter an age less than or equal to 150");
                Console.WriteLine();
                continue;
            }
            decimal price  = 10;
            if(age <= 12 || age >= 65)
            {
                price = 7;
            }

            Console.WriteLine($"The price of your ticket is GHC{price}");
            Console.WriteLine();
        }
    }
}
