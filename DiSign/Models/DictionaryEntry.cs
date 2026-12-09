using SQLite;

namespace DiSign.Models;

[Table("DictionaryEntries")]
public class DictionaryEntry
{
    [PrimaryKey]
    public string Id { get; set; } = "";

    [Indexed]
    public string Name { get; set; } = "";

    [Indexed]
    public string Category { get; set; } = "";

    public string Description { get; set; } = "";

    public bool IsLetter { get; set; }

    public string ImageFile { get; set; } = "";

    public string Symbol { get; set; } = "";
}