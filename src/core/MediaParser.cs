namespace oop_workshop.core;

public static class MediaParser
{
    public static List<MediaItem> ParseMediaItems(string csvFilePath)
    {
        var mediaItems = new List<MediaItem>();
        var data = oop_workshop.data.CsvParser.ParseFromFile("../data/data.csv");

        foreach (var item in data)
        {
            switch (item["Type"])
            {
                case "App":
                    mediaItems.Add(new App(item["Title"], item["Version"], item["Publisher"], item["Platform"], double.Parse(item["FileSize"])));
                    break;
                case "EBook":
                    mediaItems.Add(new Book(item["Title"], item["Author"], item["Language"], int.Parse(item["Pages"]), int.Parse(item["Year"]), item["ISBN"]));
                    break;
                case "VideoGame":
                    mediaItems.Add(new VideoGame(item["Title"], item["Genre"], item["Publisher"], int.Parse(item["Year"]), item["Platform"]));
                    break;
                case "Movie":
                    mediaItems.Add(new Movie(item["Title"], item["Director"], item["Language"], item["Genre"], int.Parse(item["Year"]), int.Parse(item["Duration"])));
                    break;
                case "Podcast":
                    mediaItems.Add(new Podcast(item["Title"], int.Parse(item["Year"]), item["Host"], item["Guest"], int.Parse(item["Episode"]), item["Language"], item["Genre"]));
                    break;
                case "Song":
                    mediaItems.Add(new Song(item["Title"], item["Composer"], item["Singer"], item["Genre"], item["FileType"], int.Parse(item["Year"]), int.Parse(item["Duration"]), item["Language"]));
                    break;
                case "Image":
                    mediaItems.Add(new Image(item["Title"], item["Resolution"], item["FileFormat"], item["DateTaken"]));
                    break;
            }
        }

        return mediaItems;
    }
}