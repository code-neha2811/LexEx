using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        List<string> Productname = new List<string>();
        string input;

        Console.WriteLine("Enter the product (write exit to end): ");
        input = Console.ReadLine();

        while (input.ToLower() != "exit")
        {
            // Convert first two letters to uppercase for consistent format.
            input = input.ToUpper();
            bool isValid = true;

            // Check if empty
            if (string.IsNullOrWhiteSpace(input))
            {
                isValid = false;
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Error: Product name cannot be empty!");
                Console.ResetColor();
            }
            // Check format: 2 letters + '-' + 3 digits
            else if (input.Length != 6 ||  // AA-123
                     !char.IsLetter(input[0]) ||
                     !char.IsLetter(input[1]) ||
                     input[2] != '-' ||
                     !char.IsDigit(input[3]) ||
                     !char.IsDigit(input[4]) ||
                     !char.IsDigit(input[5]))
            {
                isValid = false;
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Error: Invalid format! Use AA-123.");
                Console.ResetColor();
            }
            else
            {
                // Check number range 200-500
                int numberPart = int.Parse(input.Substring(3, 3));
                if (numberPart < 200 || numberPart > 500)
                {
                    isValid = false;
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Error: Number must be between 200 and 500.");
                    Console.ResetColor();
                }
            }

            // Add product if valid
            if (isValid)
            {
                Productname.Add(input);
                Console.WriteLine("Product added: * " + input);
            }

            // Ask for next input
            Console.WriteLine("Enter the product (write exit to end): ");
            input = Console.ReadLine();
        }

        // Display all products at the end
        Console.WriteLine("\nProducts entered:");
        foreach (var p in Productname)
        {
            Console.WriteLine("* " + p);
        }
    }
}