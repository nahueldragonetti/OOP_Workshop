namespace oop_workshop.core;

public class Image :
    IDownloadable, IRatable, IViewable
{
    public string Title { get; set; }
    public string Resolution { get; set; }
    public string FileFormat { get; set; }
    public int FileSize { get; set; }
    public string DateTaken { get; set; }
  
    public Image (string title, string resolution, string fileFormat, int fileSize, string dataTaken)
    {
        Title = title;
        Resolution = resolution;
        FileFormat = fileFormat;
        FileSize = fileSize;
        DataTaken = dataTaken;
    }


    public void Download()
    {
        Console.WriteLine($"The Image \"{title}\" was downloaded");
    }
    public void Rate()
    {
        Console.WriteLine($"The Image \"{title}\" was rated");
    }
        public void View()
    {
        Console.WriteLine($"The Image \"{title}\" was view");
    }
}