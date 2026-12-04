namespace oop_workshop.core;
public class Song : IPlayable, IDownloadable, IRatable
{
    public string Title { get; set; } 
    public string Composer { get; set; }
    public string Singer { get; set; }
    public string Genre { get; set; }
    public string FileType { get; set; }
    public int Duration { get; set; }
    public string Language { get; set; }
   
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