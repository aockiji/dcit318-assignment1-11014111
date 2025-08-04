using System;
class Program{ 
    static void Main (){
        while (true)
        {
            Console.Write("Enter your grade or enter 'N' to exit: ");
            string input = Console.ReadLine();
            if (input == "N" || input == "n")
            {
                return;
            }
            if (!double.TryParse(input, out double numGrade))
            {
                Console.WriteLine("Please enter a valid numerical grade");
                Console.WriteLine();
                continue;
            }
            if (numGrade < 0)
            {
                Console.WriteLine("Please enter a numerical grade greater than or equal to 0");
                Console.WriteLine();
                continue;
            }
            if (numGrade > 100)
            {
                Console.WriteLine("Please enter a numerical grade less than or equal to 100");
                Console.WriteLine();
                continue;
            }
            char grade = 'F';
            switch (numGrade)
            {
                case >= 90:
                    grade = 'A';
                    break;
                case >= 80:
                    grade = 'B';
                    break;
                case >= 70:
                    grade = 'C';
                    break;
                case >= 60:
                    grade = 'D';
                    break;
                default:
                    break;
            }

            Console.WriteLine($"You scored {grade}");
            Console.WriteLine();
        }
    }
}