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

    public Song(string title, string composer, string singer, string genre, string fileType, int duration, string language)
    {
        Title = title;
        Composer = composer;
        Singer = singer;
        Genre = genre;
        FileType = fileType;
        Duration = duration;
        Language = language;
    }

    public void Play()
    {
        Console.WriteLine($"The song \"{Title}\" was played");
    }
    public void Download()
    {
        Console.WriteLine($"The song \"{Title}\" was downloaded");
    }
    public void Rate(int rating)
    {
        Console.WriteLine($"The song \"{Title}\" was rated");
    }
}