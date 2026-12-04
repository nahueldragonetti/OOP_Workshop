namespace oop_workshop.core;

public class Podcast :
    MediaItem, IDownloadable, IPlayable, IRatable
{
    public string Host { get; set; }
    public string Guest { get; set; }
    public int EpisodeNumber { get; set; }
    public string Language { get; set; }
    public string Genre { get; set; }

    public Podcast(string title, int releaseYear, string host, string guest, int episodeNumber, string language, string genre)
    {
        this.Title = title;
        this.Year = releaseYear;
        this.Genre = genre;
        this.Host = host;
        this.Guest = guest;
        this.EpisodeNumber = episodeNumber;
        this.Language = language;
    }

    public void Play()
    {
        Console.WriteLine($"The Podcast \"{Title}\" was played");
    }
    public void Download()
    {
        Console.WriteLine($"The Podcast \"{Title}\" was downloaded");
    }
    public void Rate(int rating)
    {
        Console.WriteLine($"The Podcast \"{Title}\" was rated");
    }
}