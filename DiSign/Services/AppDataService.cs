using System.Data;
using System.Security.Cryptography;
using DiSign.Models;
using Microsoft.Maui.Storage;
using SQLite;

namespace DiSign.Services;

public sealed class AppDataService
{
    private static readonly Lazy<AppDataService> LazyInstance =
        new(() => new AppDataService());

    public static AppDataService Instance => LazyInstance.Value;

    private const string SessionKey = "disign_current_user_id";

    private const int SaltSize = 16;
    private const int HashSize = 32;
    private const int HashIterations = 600000;

    private readonly SemaphoreSlim _initializeLock = new(1, 1);

    private SQLiteAsyncConnection? _database;

    private bool _initialized;

    private SQLiteAsyncConnection Database =>
        _database ?? throw new InvalidOperationException(
            "La base de datos no está inicializada.");

    private AppDataService()
    {
    }

    public async Task InitializeAsync()
    {
        if (_initialized)
            return;

        await _initializeLock.WaitAsync();

        try
        {
            if (_initialized)
                return;

            string path = Path.Combine(
                FileSystem.AppDataDirectory,
                "disign_database.db3"
            );

            _database ??= new SQLiteAsyncConnection(path);

            await Database.CreateTableAsync<UserRecord>();

            await Database.CreateTableAsync<FavoriteRecord>();

            await Database.CreateTableAsync<DictionaryEntry>();
            await Database.CreateTableAsync<PracticeTestRecord>();

            await UpdateDictionaryTableAsync();

            await SeedDictionaryAsync();

            _initialized = true;
        }
        finally
        {
            _initializeLock.Release();
        }
    }

    private async Task UpdateDictionaryTableAsync()
    {
        try
        {
            await Database.ExecuteAsync(
                "ALTER TABLE DictionaryEntries ADD COLUMN ImageFile TEXT NOT NULL DEFAULT ''"
            );
        }
        catch (SQLiteException ex) when (
            ex.Message.Contains(
                "duplicate column name",
                StringComparison.OrdinalIgnoreCase))
        {
            // La columna ya existe.
        }
    }

    private async Task SeedDictionaryAsync()
    {
        var entries = new List<DictionaryEntry>
        {
            new()
            {
                Id = "hello",
                Name = "Hola",
                Category = "Saludos",
                Description = "Expresión utilizada para saludar.",
                ImageFile = "sign_hola.png"
            },

            new()
            {
                Id = "goodbye",
                Name = "Adiós",
                Category = "Saludos",
                Description = "Expresión utilizada para despedirse.",
                ImageFile = "sign_adios.png"
            },

            new()
            {
                Id = "good-morning",
                Name = "Buenos días",
                Category = "Saludos",
                Description = "Saludo utilizado durante la mañana.",
                ImageFile = "sign_buenosdias.png"
            },

            new()
            {
                Id = "good-night",
                Name = "Buenas noches",
                Category = "Saludos",
                Description = "Expresión utilizada durante la noche.",
                ImageFile = "sign_buenasnoches.png"
            },

            new()
            {
                Id = "thanks",
                Name = "Gracias",
                Category = "Saludos",
                Description = "Expresión para agradecer.",
                ImageFile = "sign_gracias.png"
            },

            new()
            {
                Id = "sorry",
                Name = "Perdón",
                Category = "Saludos",
                Description = "Expresión para pedir disculpas.",
                ImageFile = "sign_perdon.png"
            },

            new()
            {
                Id = "please",
                Name = "Por favor",
                Category = "Saludos",
                Description = "Expresión utilizada para realizar una petición.",
                ImageFile = "sign_porfavor.png"
            },

            new()
            {
                Id = "yes",
                Name = "Sí",
                Category = "Saludos",
                Description = "Expresión afirmativa.",
                ImageFile = "sign_si.png"
            },

            new()
            {
                Id = "no",
                Name = "No",
                Category = "Saludos",
                Description = "Expresión negativa.",
                ImageFile = "sign_no.png"
            }
        };

        const string alphabet = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";

        foreach (char letter in alphabet)
        {
            string lower = letter.ToString().ToLowerInvariant();

            entries.Add(new DictionaryEntry
            {
                Id = $"letter-{lower}",
                Name = letter.ToString(),
                Category = "Abecedario",
                Description = $"Seña correspondiente a la letra {letter}.",
                IsLetter = true,
                ImageFile = $"sign_{lower}.png"
            });
        }

        await Database.DeleteAllAsync<DictionaryEntry>();

        await Database.InsertAllAsync(entries);
    }

    public async Task<(bool Success, string Message)> RegisterAsync(
        string username,
        string password,
        string confirmation)
    {
        await InitializeAsync();

        username = username.Trim();

        string normalized = username.ToUpperInvariant();

        if (username.Length < 3)
            return (false, "El usuario debe tener al menos 3 caracteres.");

        if (password.Length < 8)
            return (false, "La contraseña debe tener al menos 8 caracteres.");

        if (password != confirmation)
            return (false, "Las contraseñas no coinciden.");

        var existing = await Database
            .Table<UserRecord>()
            .Where(user => user.UsernameNormalized == normalized)
            .FirstOrDefaultAsync();

        if (existing is not null)
            return (false, "Ese usuario ya está registrado.");

        byte[] salt = RandomNumberGenerator.GetBytes(SaltSize);

        byte[] hash = await Task.Run(
            () => HashPassword(password, salt)
        );

        var user = new UserRecord
        {
            Username = username,
            UsernameNormalized = normalized,
            PasswordSalt = Convert.ToBase64String(salt),
            PasswordHash = Convert.ToBase64String(hash),
            CreatedAt = DateTime.UtcNow
        };

        try
        {
            await Database.InsertAsync(user);
        }
        catch (SQLiteException)
        {
            return (false, "No se pudo registrar el usuario.");
        }

        Preferences.Default.Set(SessionKey, user.Id);

        return (true, "Cuenta creada correctamente.");
    }

    public async Task<(bool Success, string Message)> LoginAsync(
        string username,
        string password)
    {
        await InitializeAsync();

        string normalized = username.Trim().ToUpperInvariant();

        var user = await Database
            .Table<UserRecord>()
            .Where(item => item.UsernameNormalized == normalized)
            .FirstOrDefaultAsync();

        if (user is null)
            return (false, "El usuario no existe.");

        byte[] salt;
        byte[] savedHash;

        try
        {
            salt = Convert.FromBase64String(user.PasswordSalt);

            savedHash = Convert.FromBase64String(user.PasswordHash);
        }
        catch (FormatException)
        {
            return (false, "Los datos de acceso no son válidos.");
        }

        byte[] candidateHash = await Task.Run(
            () => HashPassword(password, salt)
        );

        bool valid = CryptographicOperations.FixedTimeEquals(
            savedHash,
            candidateHash
        );

        if (!valid)
            return (false, "La contraseña es incorrecta.");

        Preferences.Default.Set(SessionKey, user.Id);

        return (true, "Inicio de sesión correcto.");
    }

    private static byte[] HashPassword(
        string password,
        byte[] salt)
    {
        return Rfc2898DeriveBytes.Pbkdf2(
            password,
            salt,
            HashIterations,
            HashAlgorithmName.SHA256,
            HashSize
        );
    }

    public async Task<UserRecord?> GetCurrentUserAsync()
    {
        await InitializeAsync();

        int id = Preferences.Default.Get(SessionKey, 0);

        if (id <= 0)
            return null;

        return await Database
            .Table<UserRecord>()
            .Where(user => user.Id == id)
            .FirstOrDefaultAsync();
    }

    public void Logout()
    {
        Preferences.Default.Remove(SessionKey);
    }

    public async Task<List<DictionaryEntry>> GetEntriesAsync(
        string category = "Todas",
        string searchText = "")
    {
        await InitializeAsync();

        var entries = await Database
            .Table<DictionaryEntry>()
            .ToListAsync();

        if (category != "Todas")
        {
            entries = entries
                .Where(item => item.Category == category)
                .ToList();
        }

        if (!string.IsNullOrWhiteSpace(searchText))
        {
            string term = searchText.Trim();

            entries = entries
                .Where(item =>
                    item.Name.Contains(
                        term,
                        StringComparison.OrdinalIgnoreCase
                    ))
                .ToList();
        }

        return entries
            .OrderBy(item => item.Category)
            .ThenBy(item => item.Name)
            .ToList();
    }

    public async Task<List<DictionaryEntry>> GetAlphabetEntriesAsync()
    {
        await InitializeAsync();

        return await Database
            .Table<DictionaryEntry>()
            .Where(item => item.IsLetter)
            .ToListAsync();
    }

    public async Task<bool> IsFavoriteAsync(string entryId)
    {
        var user = await GetCurrentUserAsync();

        if (user is null)
            return false;

        var favorite = await Database
            .Table<FavoriteRecord>()
            .Where(item =>
                item.UserId == user.Id &&
                item.EntryId == entryId)
            .FirstOrDefaultAsync();

        return favorite is not null;
    }

    public async Task<bool> ToggleFavoriteAsync(string entryId)
    {
        var user = await GetCurrentUserAsync();

        if (user is null)
            return false;

        var existing = await Database
            .Table<FavoriteRecord>()
            .Where(item =>
                item.UserId == user.Id &&
                item.EntryId == entryId)
            .FirstOrDefaultAsync();

        if (existing is not null)
        {
            await Database.DeleteAsync(existing);

            return false;
        }

        await Database.InsertAsync(new FavoriteRecord
        {
            UserId = user.Id,
            EntryId = entryId
        });

        return true;
    }

    public async Task<List<DictionaryEntry>> GetFavoriteEntriesAsync()
    {
        var user = await GetCurrentUserAsync();

        if (user is null)
            return new List<DictionaryEntry>();

        var favorites = await Database
            .Table<FavoriteRecord>()
            .Where(item => item.UserId == user.Id)
            .ToListAsync();

        var ids = favorites
            .Select(item => item.EntryId)
            .ToHashSet();

        var entries = await Database
            .Table<DictionaryEntry>()
            .ToListAsync();

        return entries
            .Where(item => ids.Contains(item.Id))
            .OrderBy(item => item.Name)
            .ToList();
    }

    public async Task RecordPracticeAsync(bool learned)
    {
        var user = await GetCurrentUserAsync();

        if (user is null)
            return;

        user.StudiedCount++;

        if (learned)
            user.LearnedCount++;

        await Database.UpdateAsync(user);
    }

    public async Task SavePracticeTestAsync(
        int totalQuestions,
        int correctAnswers,
        int wrongAnswers,
        int points,
        string level)
    {
        var user = await GetCurrentUserAsync();

        if (user is null)
            return;

        var result = new PracticeTestRecord
        {
            UserId = user.Id,
            CompletedAt = DateTime.UtcNow,
            TotalQuestions = totalQuestions,
            CorrectAnswers = correctAnswers,
            WrongAnswers = wrongAnswers,
            PointsEarned = points,
            Level = level,
            IsPerfect = correctAnswers == totalQuestions
        };

        await Database.InsertAsync(result);
        user.StudiedCount += totalQuestions;
        user.LearnedCount += correctAnswers;
        await Database.UpdateAsync(user);
    }

    public async Task<(int Tests, int Correct, int Wrong, int Points, int Perfect)>
    GetPracticeSummaryAsync()
    {
        var user = await GetCurrentUserAsync();

        if (user is null)
            return (0, 0, 0, 0, 0);

        var results = await Database
            .Table<PracticeTestRecord>()
            .Where(x => x.UserId == user.Id)
            .ToListAsync();

        return (
            results.Count,

            results.Sum(x => x.CorrectAnswers),

            results.Sum(x => x.WrongAnswers),

            results.Sum(x => x.PointsEarned),

            results.Count(x => x.IsPerfect)
        );
    }

    public async Task ResetProgressAsync()
    {
        var user = await GetCurrentUserAsync();

        if (user is null)
            return;

        await Database
            .Table<PracticeTestRecord>()
            .Where(x => x.UserId == user.Id)
            .DeleteAsync();

        user.StudiedCount = 0;

        user.LearnedCount = 0;

        await Database.UpdateAsync(user);
    }
}