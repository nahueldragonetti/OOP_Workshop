namespace oop_workshop.core;

public class App :
    MediaItem, IDownloadable, IRatable, IExecutable
{
    public string Title { get; set; }
    public string Version { get; set; }
    public string Publisher { get; set; }
    public string SupportedPlatforms { get; set; }
    public string Size { get; set; }
   
       public Apps(string title, string version, string publisher, string supportedPlatforms, int size)
    {
        this.Title = title;
        this.Version = version;
        this.Publisher = publisher;
        this.SupportedPlatforms = supportedPlatforms;
        this.Size = size;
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