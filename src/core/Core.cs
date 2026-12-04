namespace oop_workshop.core;

public class CoreLayer
{
    public List<MediaItem> ParserTest()
    {
        var mediaItems = new List<MediaItem>();
        var data = oop_workshop.data.CsvParser.ParseFromFile("../data/data.csv");

        foreach (var item in data)
        {
            switch (item["Type"])
            {
                case "EBook":
                    mediaItems.Add(new Book(item["Title"], item["Author"], item["Language"], int.Parse(item["Pages"]), int.Parse(item["Year"]), item["ISBN"]));
                    break;
                case "VideoGame":
                    mediaItems.Add(new VideoGame(item["Title"], item["Genre"], item["Publisher"], int.Parse(item["Year"]), item["Platform"]));
                    break;
            }
        }

        return mediaItems;
    }
}
