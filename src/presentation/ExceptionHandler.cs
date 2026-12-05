namespace oop_workshop.presentation;

public class ExceptionHandler
{
    public static string GetValidUser(string prompt, string[] validEntries)
    {
        while (true)
        {
            Console.WriteLine(prompt);
            string? input = Console.ReadLine();
            
            try
            {
                string? match = validEntries.FirstOrDefault(
                    e => e.Equals(input, StringComparison.OrdinalIgnoreCase));

                if (match == null)
                    throw new FormatException("Input did not match any valid entry.");

                return match;
            }
            catch (FormatException)
            {
                Console.WriteLine($"Invalid input. Please enter one of: {string.Join("/", validEntries)}.");
            }
        }
    }
    
    public static int GetInt(string prompt)
    {
        while (true)
        {

            Console.WriteLine(prompt);
            

            try
            {
                int input = int.Parse(Console.ReadLine() ?? "0");

                if (input < 0 || input > 120)
                {
                    Console.WriteLine($"Please enter a number between 0 and 120.");
                    continue;
                }
                return input;
            }
            catch (FormatException)
            {
                Console.WriteLine("Invalid input. Please enter a valid number.");
            }
            catch (OverflowException)
            {
                Console.WriteLine("The number is too large or too small. Please enter a valid integer.");
            }
        }
    }
}