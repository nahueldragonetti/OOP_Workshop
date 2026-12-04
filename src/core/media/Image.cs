namespace oop_workshop.core;

public class Image :
    MediaItem, IDownloadable, IRatable, IViewable
{
    public string Resolution { get; set; }
    public string FileFormat { get; set; }
    public string DataTaken { get; set; }

    public Image(string title, string resolution, string fileFormat, string dataTaken)
    {
        this.Title = title;
        this.Resolution = resolution;
        this.FileFormat = fileFormat;
        this.DataTaken = dataTaken;
    }


    public void Download()
    {
        Console.WriteLine($"The Image \"{Title}\" was downloaded");
    }
    public void Rate(int rating)
    {
        Console.WriteLine($"The Image \"{Title}\" was rated");
    }
    public void View()
    {
        Console.WriteLine($"The Image \"{Title}\" was view");
    }
}