using Microsoft.Data.Sqlite;

namespace web.Utilities;

public static class Db
{
    public static async Task Initialize(string? connectionString)
    {
        var cs = connectionString ?? throw new InvalidOperationException("DefaultConnection is not configured");

        await using var conn = new SqliteConnection(cs);
        await conn.OpenAsync();

        await using var cmd = conn.CreateCommand();
        cmd.CommandText = """
                          CREATE TABLE IF NOT EXISTS Users (
                            Id TEXT PRIMARY KEY,
                            Name TEXT NOT NULL,
                            HashedPassword TEXT NOT NULL,
                            Role TEXT NOT NULL                              
                          );

                          CREATE TABLE IF NOT EXISTS Libraries (
                            Id TEXT PRIMARY KEY,
                            UserId TEXT NOT NULL,
                            Name TEXT NOT NULL,
                            Desc TEXT,
                            CreatedAt TEXT NOT NULL,
                            FOREIGN KEY (UserId)
                                REFERENCES Users(Id)
                                ON DELETE CASCADE
                          );

                          CREATE TABLE IF NOT EXISTS Books (
                            Id TEXT PRIMARY KEY,
                            Author TEXT NOT NULL,
                            Title TEXT NOT NULL,
                            LibId TEXT NOT NULL,
                            FOREIGN KEY (LibId)
                                REFERENCES Libraries(Id)
                                ON DELETE CASCADE
                          );
                          """;
        await cmd.ExecuteNonQueryAsync();
    }
}