namespace oop_workshop.core;

public class Podcast :
    IDownloadable, IPlayable, IRatable
{
    public string Title { get; set; }
    public int ReleaseYear { get; set; }
    public string Host { get; set; }
    public string Guest { get; set; }
    public int EpisodeNumber { get; set; }
    public string Language { get; set; }
  
    public Podcast(string title, int releaseYear, string host, string guest, int episodeNumber, string language)
    {
        Title = title;
        Genre = genre;
        Host = host;
        Guest = guest;
        EpisodeNumber = episodeNumber;
        Language = language;
    }

    public void Play()
    {
        Console.WriteLine($"The Podcast \"{title}\" was played");
    }
    public void Download()
    {
        Console.WriteLine($"The Podcast \"{title}\" was downloaded");
    }
    public void Rate()
    {
        Console.WriteLine($"The Podcast \"{title}\" was rated");
    }
}