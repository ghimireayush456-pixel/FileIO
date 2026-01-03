/// <summary>
/// Business logic layer for verse operations.
/// </summary>
public class VerseLogic
{
    private VerseDAO _verseDAO;

    public VerseLogic()
    {
        _verseDAO = new VerseDAO();
    }

    /// <summary>
    /// Calls DAO to write verses to file.
    /// </summary>
    public string WriteVersesToFile(string filename)
    {
        return _verseDAO.WriteVersesToFile(filename);
    }

    /// <summary>
    /// Calls DAO to read verses from file.
    /// </summary>
    public string ReadVersesFromFile(string filename)
    {
        return _verseDAO.ReadVersesFromFile(filename);
    }
}