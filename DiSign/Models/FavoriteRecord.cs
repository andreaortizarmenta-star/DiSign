using SQLite;

namespace DiSign.Models;

[Table("Favorites")]
public class FavoriteRecord
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    [Indexed]
    public int UserId { get; set; }

    [Indexed]
    public string EntryId { get; set; } = "";
}