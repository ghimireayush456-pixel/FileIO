using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using ServiceStack.Text; 

/// <summary>
/// Data Access Object for verse data, handles file I/O.
/// </summary>
public class VerseDAO
{
    private List<VerseDataModel> _verses;

    public VerseDAO()
    {
        _verses = new List<VerseDataModel>();
    }

    /// <summary>
    /// Saves verses to a file based on extension (.txt, .json, .csv).
    /// </summary>
    public string WriteVersesToFile(string fileName)
    {
        string serialized = string.Empty;
        string extension = Path.GetExtension(fileName).ToLower();

        try
        {
            switch (extension)
            {
                case ".txt":
                    serialized = string.Join(Environment.NewLine, _verses.Select(v => v.ToString()));
                    break;
                case ".json":
                    serialized = JsonSerializer.SerializeToString(_verses);
                    break;
                case ".csv":
                    serialized = CsvSerializer.SerializeToString(_verses);
                    break;
                default:
                    return "File not recognized.";
            }
            File.WriteAllText(fileName, serialized);
            return $"Data saved to {fileName}";
        }
        catch (Exception ex)
        {
            return $"Error: {ex.Message}";
        }
    }

    /// <summary>
    /// Loads verses from a file based on extension.
    /// </summary>
    public string ReadVersesFromFile(string fileName)
    {
        List<VerseDataModel> dataVerses = new List<VerseDataModel>();
        string data = string.Empty;
        string extension = Path.GetExtension(fileName).ToLower();

        try
        {
            data = File.ReadAllText(fileName);
        }
        catch (Exception ex)
        {
            return $"Error reading file: {ex.Message}";
        }

        try
        {
            switch (extension)
            {
                case ".txt":
                    var lines = data.Split(new[] { Environment.NewLine }, StringSplitOptions.RemoveEmptyEntries);
                    int idCounter = _verses.Any() ? _verses.Max(v => v.Id) + 1 : 1;
                    foreach (var line in lines)
                    {
                        var verse = ConvertTxtToVerseDataModel(line);
                        if (verse != null)
                        {
                            verse.Id = idCounter++;
                            dataVerses.Add(verse);
                        }
                    }
                    break;
                case ".json":
                    dataVerses = JsonSerializer.DeserializeFromString<List<VerseDataModel>>(data);
                    break;
                case ".csv":
                    dataVerses = CsvSerializer.DeserializeFromString<List<VerseDataModel>>(data);
                    break;
                default:
                    return "File type not supported.";
            }

            // Add to main list
            int maxId = _verses.Any() ? _verses.Max(v => v.Id) : 0;
            foreach (var v in dataVerses)
            {
                v.Id = ++maxId;
                _verses.Add(v);
            }
            return "Verses loaded successfully.";
        }
        catch (Exception ex)
        {
            return $"Error parsing file: {ex.Message}";
        }
    }

    /// <summary>
    /// Converts a line from the text file to VerseDataModel.
    /// </summary>
    private VerseDataModel ConvertTxtToVerseDataModel(string line)
    {
        var values = line.Split(new[] { " * " }, StringSplitOptions.None);
        if (values.Length != 4)
            return null;

        try
        {
            return new VerseDataModel
            {
                Verse = values[0],
                Meaning = values[1],
                Chapter = int.Parse(values[2]),
                Importance = int.Parse(values[3])
            };
        }
        catch
        {
            return null;
        }
    }
}