using System;

class TicketPriceCalculator
{
    static void Main(string[] args)
    {
        Console.WriteLine("Ticket Price Calculator");
        Console.WriteLine("----------------------");
        Console.WriteLine("Enter 'exit' to quit the program.");

        while (true)
        {
            // Prompt user for age
            Console.Write("\nEnter your age: ");
            string input = Console.ReadLine();

            // Check if user wants to exit
            if (input.ToLower() == "exit")
            {
                Console.WriteLine("Exiting program...");
                break;
            }

            // Validate input and convert to integer
            if (int.TryParse(input, out int age))
            {
                // Check if age is valid (non-negative)
                if (age >= 0)
                {
                    // Determine ticket price
                    decimal ticketPrice = (age <= 12 || age >= 65) ? 7.00m : 10.00m;

                    // Display result
                    Console.WriteLine($"Your ticket price is: GHC{ticketPrice:F2}");
                }
                else
                {
                    Console.WriteLine("Error: Age cannot be negative. Please try again.");
                }
            }
            else
            {
                Console.WriteLine("Error: Please enter a valid age or 'exit' to quit.");
            }
        }
    }
}