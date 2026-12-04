namespace oop_workshop.core;

public class Image : 
    MediaItem, IDownloadable, IRatable, IViewable
{
    public string Title { get; set; }
    public string Resolution { get; set; }
    public string FileFormat { get; set; }
    public int FileSize { get; set; }
    public string DateTaken { get; set; }
  
    public Image (string title, string resolution, string fileFormat, int fileSize, string dataTaken)
    {
        this.Title = title;
        this.Resolution = resolution;
        this.FileFormat = fileFormat;
        this.FileSize = fileSize;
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