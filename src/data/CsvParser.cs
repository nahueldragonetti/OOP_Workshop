namespace oop_workshop.data;

using System.IO;

public static class CsvParser
{
    public static List<Dictionary<string, string>> ParseFromFile(string filePath)
    {
        var lines = File.ReadAllLines(filePath);
        var header = lines[0].Split(',').ToList();
        var rows = new List<Dictionary<string, string>>();

        foreach (string line in lines[1..])
        {
            string[] values = line.Split(',');

            var row = new Dictionary<string, string>();
            for (int i = 0; i < header.Count; i++)
                row[header[i]] = values[i];

            rows.Add(row);
        }

        return rows;
    }
}