namespace oop_workshop.presentation;

using oop_workshop.core;
class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Hello, World!");

        var mediaItems = MediaParser.ParseMediaItems("../data/data.csv");

        foreach (var item in mediaItems)
        {
            if (item is Book book)
                Console.WriteLine($"Book: {book.Title}, Author: {book.Author}, Language: {book.Language}, Pages: {book.Pages}, Year: {book.Year}, ISBN: {book.ISBN}");
        }

        // Code to initialize the User
        string Name = InputProcessor.GetName();
        string Ssn = InputProcessor.GetSSN();
        string UserType = InputProcessor.GetValidUserType();
        int Age = InputProcessor.GetAge();
        
        switch(UserType) 
        {
            case "Admin":
                User userAdmin = new Admin(Ssn, Name, Age);
                break;
            case "Borrower":
                User userBorrower = new Borrower(Ssn, Name, Age);
                break;
            case "Employee":
                User UserEmployee = new Employee(Ssn, Name, Age);
                break;
        }
    }
}