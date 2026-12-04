namespace oop_workshop.core;

public static class InputProcessor
{
    public string SelectedUser;
    public string Name;
    public string SSN;
    public static string GetValidUserType()
    {
        SelectedUser =  ExceptionHandler.GetValidUser("Please enter the status you wish to enter the application with:", { "Admin", "Borrower", "Employee" })
        return SelectedUser;
    }

    public static string GetName()
    {
        Console.WriteLine("Please enter your name :");
        Console.ReadLine(Name);
        return Name;
    }

    public static string GetSSN()
    {
        Console.WriteLine("Please enter your SSN :");
        Console.ReadLine(SSN);
        return SSN;
    }
    
    
}