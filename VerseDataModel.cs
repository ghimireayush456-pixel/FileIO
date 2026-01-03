using System;

/// <summary>
/// Represents a verse with its properties.
/// </summary>
public class VerseDataModel
{
    public int Id { get; set; }
    public string Verse { get; set; }
    public string Meaning { get; set; }
    public int Chapter { get; set; }
    public int Importance { get; set; }

    /// <summary>
    /// Overrides ToString to format the verse data for text files.
    /// Uses "* " as separator.
    /// </summary>
    public override string ToString()
    {
        return $"{Verse} * {Meaning} * {Chapter} * {Importance}";
    }
}