using System;

class TriangleTypeIdentifier
{
    static void Main(string[] args)
    {
        Console.WriteLine("Triangle Type Identifier");
        Console.WriteLine("-----------------------");
        Console.WriteLine("Enter 'exit' to quit the program.");

        while (true)
        {
            Console.Write("\nEnter the length of side 1 (or 'exit' to quit): ");
            string? input1 = Console.ReadLine();

            // Check for null input and exit condition
            if (input1 is null)
            {
                Console.WriteLine("Error: Invalid input. Please try again.");
                continue;
            }
            if (input1.ToLower() == "exit")
            {
                Console.WriteLine("Exiting program...");
                break;
            }

            Console.Write("Enter the length of side 2: ");
            string? input2 = Console.ReadLine();

            if (input2 is null)
            {
                Console.WriteLine("Error: Invalid input. Please try again.");
                continue;
            }
            if (input2.ToLower() == "exit")
            {
                Console.WriteLine("Exiting program...");
                break;
            }

            Console.Write("Enter the length of side 3: ");
            string? input3 = Console.ReadLine();

            if (input3 is null)
            {
                Console.WriteLine("Error: Invalid input. Please try again.");
                continue;
            }
            if (input3.ToLower() == "exit")
            {
                Console.WriteLine("Exiting program...");
                break;
            }

            // Validate inputs
            if (double.TryParse(input1, out double side1) &&
                double.TryParse(input2, out double side2) &&
                double.TryParse(input3, out double side3))
            {
                // Check for positive sides
                if (side1 > 0 && side2 > 0 && side3 > 0)
                {
                    // Determine triangle type
                    string triangleType;
                    if (side1 == side2 && side2 == side3)
                        triangleType = "Equilateral";
                    else if (side1 == side2 || side2 == side3 || side1 == side3)
                        triangleType = "Isosceles";
                    else
                        triangleType = "Scalene";

                    Console.WriteLine($"The triangle is: {triangleType}");
                }
                else
                {
                    Console.WriteLine("Error: Side lengths must be positive. Please try again.");
                }
            }
            else
            {
                Console.WriteLine("Error: Please enter valid numerical side lengths or 'exit' to quit.");
            }
        }

        Console.WriteLine("\nPress any key to exit...");
        Console.ReadKey();
    }
}