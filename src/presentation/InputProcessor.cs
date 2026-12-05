namespace oop_workshop.presentation;

public static class InputProcessor
{
    public static string GetValidUserType()
    {
        return ExceptionHandler.GetValidUser(
            "Please enter the status you wish to enter the application with:",
            new[] { "Admin", "Borrower", "Employee" });
    }

    public static string GetName()
    {
        Console.WriteLine("Please enter your name:");
        return Console.ReadLine() ?? string.Empty;
    }

    public static string GetSSN()
    {
        Console.WriteLine("Please enter your SSN:");
        return Console.ReadLine() ?? string.Empty;
    }

    public static int GetAge()
    {
        return ExceptionHandler.GetInt(
            "Please enter a valid age:");
    }
}