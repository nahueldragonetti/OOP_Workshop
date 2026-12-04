namespace oop_workshop.core;

public class CoreLayer
{
    public void ParserTest()
    {
        var data = oop_workshop.data.CsvParser.ParseFromFile("../data/data.csv");
        for (int i = 0; i < data.Count; i++)
        {
            var item = data[i];

            if (item["Type"] == "EBook")
            {
                var ebook = new Book(item["Title"], item["Author"], item["Language"], int.Parse(item["Pages"]), int.Parse(item["Year"]), item["ISBN"]);
                Console.WriteLine($"Book: {ebook.Title}, {ebook.Author}, {ebook.Language}, {ebook.Pages} pages, {ebook.ReleaseYear}, ISBN: {ebook.ISBN}");
            }
        }
    }
}
