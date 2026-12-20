using Microsoft.Data.Sqlite;

namespace SafeBrowser;

public sealed class KeywordRepository
{
    private static readonly Lazy<KeywordRepository> instance = new Lazy<KeywordRepository>(() => new KeywordRepository());

    private readonly string connectionString;

    private KeywordRepository()
    {
        string databasePath = Path.Combine(AppContext.BaseDirectory, "blocked.db");
        connectionString = "Data Source=" + databasePath;
    }

    public static KeywordRepository Instance
    {
        get { return instance.Value; }
    }

    public async Task InitializeAsync()
    {
        using (SqliteConnection connection = new SqliteConnection(connectionString))
        {
            await connection.OpenAsync();

            SqliteCommand command = connection.CreateCommand();
            command.CommandText = @"CREATE TABLE IF NOT EXISTS Keywords (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                Keyword TEXT NOT NULL UNIQUE COLLATE NOCASE
            )";
            await command.ExecuteNonQueryAsync();
        }
    }

    public async Task<List<string>> GetAllAsync()
    {
        List<string> keywords = new List<string>();

        using (SqliteConnection connection = new SqliteConnection(connectionString))
        {
            await connection.OpenAsync();

            SqliteCommand command = connection.CreateCommand();
            command.CommandText = "SELECT Keyword FROM Keywords ORDER BY Id";

            using (SqliteDataReader reader = await command.ExecuteReaderAsync())
            {
                while (await reader.ReadAsync())
                {
                    keywords.Add(reader.GetString(0));
                }
            }
        }

        return keywords;
    }

    public async Task<bool> AddAsync(string keyword)
    {
        using (SqliteConnection connection = new SqliteConnection(connectionString))
        {
            await connection.OpenAsync();

            SqliteCommand checkCommand = connection.CreateCommand();
            checkCommand.CommandText = "SELECT COUNT(*) FROM Keywords WHERE Keyword = @keyword";
            checkCommand.Parameters.AddWithValue("@keyword", keyword);

            int count = Convert.ToInt32(await checkCommand.ExecuteScalarAsync());
            if (count > 0)
            {
                return false;
            }

            SqliteCommand insertCommand = connection.CreateCommand();
            insertCommand.CommandText = "INSERT INTO Keywords (Keyword) VALUES (@keyword)";
            insertCommand.Parameters.AddWithValue("@keyword", keyword);
            await insertCommand.ExecuteNonQueryAsync();

            return true;
        }
    }

    public async Task<bool> DeleteAsync(string keyword)
    {
        using (SqliteConnection connection = new SqliteConnection(connectionString))
        {
            await connection.OpenAsync();

            SqliteCommand command = connection.CreateCommand();
            command.CommandText = "DELETE FROM Keywords WHERE Keyword = @keyword";
            command.Parameters.AddWithValue("@keyword", keyword);

            int rows = await command.ExecuteNonQueryAsync();
            return rows > 0;
        }
    }
}
