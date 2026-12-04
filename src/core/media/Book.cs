namespace oop_workshop.core;

public class Book :
    IDownloadable, IReadable, IViewable, IRatable
{
    public string Title { get; set; }
    public string Author { get; set; }
    public string Language { get; set; }
    public int Pages { get; set; }
    public int ReleaseYear { get; set; }
    public string ISBN { get; set; }

    public Book(string title, string author, string language, int pages, int releaseYear, string isbn)
    {
        Title = title;
        Author = author;
        Language = language;
        Pages = pages;
        ReleaseYear = releaseYear;
        ISBN = isbn;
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