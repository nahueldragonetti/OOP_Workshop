namespace oop_workshop.core;

public class VideoGame :
    MediaItem, IDownloadable, IPlayable, IRatable, ICompletable
{
    public string Genre { get; set; }
    public string Publisher { get; set; }
    public string SupportedPlatforms { get; set; }

    public VideoGame(string title, string genre, string publisher, int releaseYear, string supportedPlatforms)
    {
        this.Title = title;
        this.Genre = genre;
        this.Publisher = publisher;
        this.Year = releaseYear;
        this.SupportedPlatforms = supportedPlatforms;
    }

    public void Play()
    {
        Console.WriteLine($"The VideoGame \"{Title}\" was played");
    }
    public void Download()
    {
        Console.WriteLine($"The VideoGame \"{Title}\" was downloaded");
    }
    public void Rate(int rating)
    {
        Console.WriteLine($"The VideoGame \"{Title}\" was rated {rating}");
    }
    public void Complete()
    {
        Console.WriteLine($"The VideoGame \"{Title}\" was completed");
    }
}