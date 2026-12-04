namespace oop_workshop.core;

public class Movie :
    MediaItem, IPlayable, IDownloadable, IRatable
{
    public string Director { get; set; }
    public string Language { get; set; }
    public string Genre { get; set; }
    public int Duration { get; set; }

    public Movie(string title, string director, string language, string genre, int releaseYear, int duration)
    {
        this.Title = title;
        this.Director = director;
        this.Language = language;
        this.Genre = genre;
        this.Year = releaseYear;
        this.Duration = duration;
    }
    public void Play()
    {
        Console.WriteLine($"The movie \"{Title}\" was played");
    }
    public void Download()
    {
        Console.WriteLine($"The movie \"{Title}\" was downloaded");
    }
    public void Rate(int rating)
    {
        Console.WriteLine($"The movie \"{Title}\" was rated");
    }
}