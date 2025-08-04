using System;
class Program
{
    static void Main()
    {
        while (true)
        {
            Console.Write($"Enter length of side 1: ");
            string input = Console.ReadLine();

            if (!int.TryParse(input, out int side1))
            {
                Console.WriteLine("Please enter a valid length");
                Console.WriteLine();
                continue;
            }
            if(side1 <= 0)
            {
                Console.WriteLine("Please enter a valid length");
                Console.WriteLine();
                continue;
            }
            Console.Write($"Enter length of side 2: ");
            input = Console.ReadLine();

            if (!int.TryParse(input, out int side2))
            {
                Console.WriteLine("Please enter a valid length");
                Console.WriteLine();
                continue;
            }
            if (side2 <= 0)
            {
                Console.WriteLine("Please enter a valid length");
                Console.WriteLine();
                continue;
            }

            Console.Write($"Enter length of side 3: ");
            input = Console.ReadLine();

            if (!int.TryParse(input, out int side3))
            {
                Console.WriteLine("Please enter a valid length");
                Console.WriteLine();
                continue;
            }
            if (side3 <= 0)
            {
                Console.WriteLine("Please enter a valid length");
                Console.WriteLine();
                continue;
            }

            if (side1 + side2 <= side3 || side1 + side3 <= side2 || side2 + side3 <= side1)
            {
                Console.WriteLine("Not a valid triangle");
                continue;
            }

            string triangleType = "Scalene";
            if(side1 == side2 && side2 == side3)
            {
                triangleType = "Equilateral";
            }
            else if (side1 == side2 || side2 == side3 || side1 == side3)
            {
                triangleType = "Isosceles";
            }

            
            Console.WriteLine($"The triangle type is {triangleType}");
            Console.WriteLine();

            Console.Write("Enter N to exit or any other key to continue");
            input = Console.ReadLine();
            if (input == "N" || input == "n")
            {
                return;
            }
            
        }
    }
}
