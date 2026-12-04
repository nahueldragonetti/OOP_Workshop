namespace oop_workshop.core;

public class Book :
    MediaItem, IDownloadable, IReadable, IViewable, IRatable
{
    public string Author { get; set; }
    public string Language { get; set; }
    public int Pages { get; set; }
    public string ISBN { get; set; }

    public Book(string title, string author, string language, int pages, int releaseYear, string isbn)
    {
        this.Title = title;
        this.Author = author;
        this.Language = language;
        this.Pages = pages;
        this.Year = releaseYear;
        this.ISBN = isbn;
    }

    public void Read()
    {
        Console.WriteLine($"The book \"{Title}\" was read");
    }

    public void Download()
    {
        Console.WriteLine($"The book \"{Title}\" was downloaded");
    }

    public void View()
    {
        Console.WriteLine($"The book \"{Title}\" was viewed");
    }

    public void Rate(int rating)
    {
        Console.WriteLine($"The book \"{Title}\" was rated {rating}");
    }
}