using Microsoft.Data.Sqlite;

namespace AppDataEditor;

public class AppDataRepository
{
    private readonly string _connectionString;

    public AppDataRepository(string dbPath)
    {
        _connectionString = $"Data Source={dbPath}";
        Initialise();
    }

    private void Initialise()
    {
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();
        var cmd = connection.CreateCommand();
        cmd.CommandText = """
            CREATE TABLE IF NOT EXISTS AppData (
                Id        INTEGER PRIMARY KEY AUTOINCREMENT,
                AppGuid   TEXT NOT NULL,
                DllName   TEXT NOT NULL,
                ClassName TEXT NOT NULL,
                VoiceId   TEXT NOT NULL
            );
            """;
        cmd.ExecuteNonQuery();

        cmd.CommandText = """
            CREATE TABLE IF NOT EXISTS OriginHost (
                Id         INTEGER PRIMARY KEY AUTOINCREMENT,
                OriginHost TEXT NOT NULL
            );
            """;
        cmd.ExecuteNonQuery();
    }

    public List<AppData> LoadAll()
    {
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();
        var cmd = connection.CreateCommand();
        cmd.CommandText = "SELECT Id, AppGuid, DllName, ClassName, VoiceId FROM AppData ORDER BY Id;";

        var results = new List<AppData>();
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            results.Add(new AppData
            {
                Id        = reader.GetInt32(0),
                AppGuid   = reader.GetString(1),
                DllName   = reader.GetString(2),
                ClassName = reader.GetString(3),
                VoiceId   = reader.GetString(4)
            });
        }
        return results;
    }

    public AppData? GetByAppGuid(string appGuid)
    {
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();
        var cmd = connection.CreateCommand();
        cmd.CommandText = """
            SELECT Id, AppGuid, DllName, ClassName, VoiceId
            FROM AppData WHERE AppGuid = $appGuid LIMIT 1;
            """;
        cmd.Parameters.AddWithValue("$appGuid", appGuid);

        using var reader = cmd.ExecuteReader();
        if (!reader.Read()) return null;

        return new AppData
        {
            Id        = reader.GetInt32(0),
            AppGuid   = reader.GetString(1),
            DllName   = reader.GetString(2),
            ClassName = reader.GetString(3),
            VoiceId   = reader.GetString(4)
        };
    }

    public void Insert(AppData record)
    {
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();
        var cmd = connection.CreateCommand();
        cmd.CommandText = """
            INSERT INTO AppData (AppGuid, DllName, ClassName, VoiceId)
            VALUES ($appGuid, $dllName, $className, $voiceId);
            SELECT last_insert_rowid();
            """;
        cmd.Parameters.AddWithValue("$appGuid",   record.AppGuid);
        cmd.Parameters.AddWithValue("$dllName",   record.DllName);
        cmd.Parameters.AddWithValue("$className", record.ClassName);
        cmd.Parameters.AddWithValue("$voiceId",   record.VoiceId);
        record.Id = Convert.ToInt32(cmd.ExecuteScalar());
    }

    public void Update(AppData record)
    {
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();
        var cmd = connection.CreateCommand();
        cmd.CommandText = """
            UPDATE AppData
            SET AppGuid   = $appGuid,
                DllName   = $dllName,
                ClassName = $className,
                VoiceId   = $voiceId
            WHERE Id = $id;
            """;
        cmd.Parameters.AddWithValue("$id",        record.Id);
        cmd.Parameters.AddWithValue("$appGuid",   record.AppGuid);
        cmd.Parameters.AddWithValue("$dllName",   record.DllName);
        cmd.Parameters.AddWithValue("$className", record.ClassName);
        cmd.Parameters.AddWithValue("$voiceId",   record.VoiceId);
        cmd.ExecuteNonQuery();
    }

    public void Delete(int id)
    {
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();
        var cmd = connection.CreateCommand();
        cmd.CommandText = "DELETE FROM AppData WHERE Id = $id;";
        cmd.Parameters.AddWithValue("$id", id);
        cmd.ExecuteNonQuery();
    }

    // ── OriginHost ────────────────────────────────────────────────────────────

    public List<OriginHost> LoadAllOriginHosts()
    {
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();
        var cmd = connection.CreateCommand();
        cmd.CommandText = "SELECT Id, OriginHost FROM OriginHost ORDER BY Id;";

        var results = new List<OriginHost>();
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            results.Add(new OriginHost
            {
                Id             = reader.GetInt32(0),
                OriginHostName = reader.GetString(1)
            });
        }
        return results;
    }

    public void InsertOriginHost(OriginHost record)
    {
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();
        var cmd = connection.CreateCommand();
        cmd.CommandText = """
            INSERT INTO OriginHost (OriginHost)
            VALUES ($originHost);
            SELECT last_insert_rowid();
            """;
        cmd.Parameters.AddWithValue("$originHost", record.OriginHostName);
        record.Id = Convert.ToInt32(cmd.ExecuteScalar());
    }

    public void UpdateOriginHost(OriginHost record)
    {
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();
        var cmd = connection.CreateCommand();
        cmd.CommandText = """
            UPDATE OriginHost
            SET OriginHost = $originHost
            WHERE Id = $id;
            """;
        cmd.Parameters.AddWithValue("$id",         record.Id);
        cmd.Parameters.AddWithValue("$originHost", record.OriginHostName);
        cmd.ExecuteNonQuery();
    }

    public void DeleteOriginHost(int id)
    {
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();
        var cmd = connection.CreateCommand();
        cmd.CommandText = "DELETE FROM OriginHost WHERE Id = $id;";
        cmd.Parameters.AddWithValue("$id", id);
        cmd.ExecuteNonQuery();
    }
}
