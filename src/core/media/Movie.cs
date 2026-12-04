namespace oop_workshop.core;
public class Movie : IPlayable, IDownloadable, IRatable 
{
    public string Title { get; set; } 
    public string Director { get; set; }
    public string Language { get; set; }
    public string Genre { get; set; }
    public int ReleaseYear { get; set; }
    public int Duration { get; set; }
   
   public Movie (string title, string director, string language, string genre, int releaseYear, int duration )
    {
        Title = title;
        Director = director;
        Language = language;
        Genre = genre;
        ReleaseYear = releaseYear;
        Duration = duration;        
    }
    public void Play()
    {
        Console.WriteLine($"The movie \"{title}\" was played");
    }
    public void Download()
    {
        Console.WriteLine($"The movie \"{title}\" was downloaded");
    }
    public void Rate()
    {
        Console.WriteLine($"The movie \"{title}\" was rated");
    }
}