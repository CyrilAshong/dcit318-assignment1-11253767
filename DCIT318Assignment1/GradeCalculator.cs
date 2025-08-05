using System;

class GradeCalculator
{
    static void Main(string[] args)
    {
        Console.WriteLine("Grade Calculator");
        Console.WriteLine("---------------");
        Console.WriteLine("Enter 'exit' to quit the program.");

        while (true)
        {
            // Prompt user for numerical grade
            Console.Write("\nEnter a numerical grade (0-100): ");
            string input = Console.ReadLine();

            // Check if user wants to exit
            if (input.ToLower() == "exit")
            {
                Console.WriteLine("Exiting program...");
                break;
            }

            // Validate input and convert to double
            if (double.TryParse(input, out double grade))
            {
                // Check if grade is within valid range
                if (grade >= 0 && grade <= 100)
                {
                    // Determine letter grade
                    string letterGrade;
                    if (grade >= 90)
                        letterGrade = "A";
                    else if (grade >= 80)
                        letterGrade = "B";
                    else if (grade >= 70)
                        letterGrade = "C";
                    else if (grade >= 60)
                        letterGrade = "D";
                    else
                        letterGrade = "F";

                    // Display result
                    Console.WriteLine($"Your letter grade is: {letterGrade}");
                }
                else
                {
                    Console.WriteLine("Error: Grade must be between 0 and 100. Please try again.");
                }
            }
            else
            {
                Console.WriteLine("Error: Please enter a valid numerical grade or 'exit' to quit.");
            }
        }

        // Keep console window open
        Console.WriteLine("\nPress any key to exit...");
        Console.ReadKey();
    }
}