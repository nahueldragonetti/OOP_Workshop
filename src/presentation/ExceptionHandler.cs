namespace oop_workshop.core;

public class ExceptionHandler
{
    public static string GetValidUser(string prompt, string[] validEntries)
    {
        while (true)
        {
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
}