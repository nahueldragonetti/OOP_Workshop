namespace oop_workshop.presentation;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Hello, World!");
        core.CoreLayer coreLayer = new core.CoreLayer();
        var mediaItems = coreLayer.ParserTest();
        foreach (var item in mediaItems)
        {
            Console.WriteLine($"Title: {item.Title}, Year: {item.Year}, Type: {item.GetType().Name}");
        }
    }
}
