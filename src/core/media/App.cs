namespace oop_workshop.core;
public class Apps : IDownloadable, IRatable, IExecutable
{
    public string Title { get; set; } 
    public string Version { get; set; }
    public string Publisher { get; set; }
    public string SupportedPlatforms { get; set; }
    public string Size { get; set; }
   
       public Song(string title, string author, string language, int pages, int releaseYear, string isbn)
    {
        Title = title;
        Composer = composer;
        Singer = singer;
        Pages = pages;
        Genre = genre;
        FileType = fileType;
        Duration = duration;
        Language = language;
    }

    public void Play()
    {
        Console.WriteLine($"The song \"{title}\" was played");
    }
    public void Download()
    {
        Console.WriteLine($"The song \"{title}\" was downloaded");
    }
    public void Rate()
    {
        Console.WriteLine($"The song \"{title}\" was rated");
    }
}