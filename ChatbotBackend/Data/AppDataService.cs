using Microsoft.Data.Sqlite;

namespace ChatbotBackend.Data;

public class AppDataService
{
    private readonly string _connectionString;

    public AppDataService(IConfiguration configuration)
    {
        var dbPath = configuration["AppData:DatabasePath"] ?? "appdata.db";
        _connectionString = $"Data Source={dbPath}";
    }

    public void Initialise()
    {
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();

        var command = connection.CreateCommand();
        command.CommandText = """
            CREATE TABLE IF NOT EXISTS AppData (
                Id        INTEGER PRIMARY KEY AUTOINCREMENT,
                AppGuid   TEXT NOT NULL,
                DllName   TEXT NOT NULL,
                ClassName TEXT NOT NULL,
                VoiceId   TEXT NOT NULL
            );
            """;
        command.ExecuteNonQuery();

        command.CommandText = """
            CREATE TABLE IF NOT EXISTS OriginHost (
                Id         INTEGER PRIMARY KEY AUTOINCREMENT,
                OriginHost TEXT NOT NULL
            );
            """;
        command.ExecuteNonQuery();
    }

    public AppData? GetByAppGuid(string appGuid)
    {
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();

        var command = connection.CreateCommand();
        command.CommandText = """
            SELECT Id, AppGuid, DllName, ClassName, VoiceId
            FROM AppData
            WHERE AppGuid = $appGuid
            LIMIT 1;
            """;
        command.Parameters.AddWithValue("$appGuid", appGuid);

        using var reader = command.ExecuteReader();
        if (!reader.Read())
            return null;

        return new AppData
        {
            Id        = reader.GetInt32(0),
            AppGuid   = reader.GetString(1),
            DllName   = reader.GetString(2),
            ClassName = reader.GetString(3),
            VoiceId   = reader.GetString(4)
        };
    }

    public string[] GetAllOriginHosts()
    {
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();

        var command = connection.CreateCommand();
        command.CommandText = "SELECT OriginHost FROM OriginHost ORDER BY Id;";

        var results = new List<string>();
        using var reader = command.ExecuteReader();
        while (reader.Read())
            results.Add(reader.GetString(0));

        return results.ToArray();
    }
}
