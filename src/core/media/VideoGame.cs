namespace oop_workshop.core;

public class VideoGame :
    IDownloadable, IPlayable, IRatable, ICompletable
{
    public string Title { get; set; }
    public string Genre { get; set; }
    public string Publisher { get; set; }
    public int ReleaseYear { get; set; }
    public string SupportedPlatforms { get; set; }
  
    public VideoGame(string title, string genre, string publisher, int releaseYear, string supportedPlatforms)
    {
        Title = title;
        Genre = genre;
        Publisher = publisher;
        ReleaseYear = releaseYear;
        SupportedPlatforms = supportedPlatforms;
    }

    public void Play()
    {
        Console.WriteLine($"The VideoGame \"{title}\" was played");
    }
    public void Download()
    {
        Console.WriteLine($"The VideoGame \"{title}\" was downloaded");
    }
    public void Rate()
    {
        Console.WriteLine($"The VideoGame \"{title}\" was rated");
    }
        public void Complete()
    {
        Console.WriteLine($"The VideoGame \"{title}\" was completed");
    }
}