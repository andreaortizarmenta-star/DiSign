using SQLite;

namespace DiSign.Models;

[Table("Users")]
public class UserRecord
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    [Unique]
    public string UsernameNormalized { get; set; } = "";

    public string Username { get; set; } = "";

    public string PasswordSalt { get; set; } = "";

    public string PasswordHash { get; set; } = "";

    public int StudiedCount { get; set; }

    public int LearnedCount { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}