namespace oop_workshop.presentation;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Hello, World!");

        var mediaItems = oop_workshop.core.MediaParser.ParseMediaItems("../data/data.csv");

        foreach (var item in mediaItems)
        {
            if (item is oop_workshop.core.Book book)
                Console.WriteLine($"Book: {book.Title}, Author: {book.Author}, Language: {book.Language}, Pages: {book.Pages}, Year: {book.Year}, ISBN: {book.ISBN}");

        }
    }
}
