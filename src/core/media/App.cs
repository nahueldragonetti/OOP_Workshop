namespace oop_workshop.core;

public class App :
    MediaItem, IDownloadable, IRatable, IExecutable
{
    public string Version { get; set; }
    public string Publisher { get; set; }
    public string SupportedPlatforms { get; set; }
    public double FileSize { get; set; }

    public App(string title, string version, string publisher, string supportedPlatforms, double fileSize)
    {
        this.Title = title;
        this.Version = version;
        this.Publisher = publisher;
        this.SupportedPlatforms = supportedPlatforms;
        this.FileSize = fileSize;
    }

    public void Play()
    {
        Console.WriteLine($"The song \"{Title}\" was executed");
    }
    public void Download()
    {
        Console.WriteLine($"The song \"{Title}\" was downloaded");
    }
    public void Rate(int rating)
    {
        Console.WriteLine($"The song \"{Title}\" was rated");
    }
    public void Execute()
    {
        Console.WriteLine($"The app \"{Title}\" was executed");
    }
}