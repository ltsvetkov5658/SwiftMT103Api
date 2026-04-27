using Microsoft.Data.Sqlite;

namespace SwiftMT103Api2.Repositories
{
    public class DatabaseInitializer
    {
        private readonly string _connectionString;

        public DatabaseInitializer(string connectionString)
        {
            _connectionString = connectionString;
        }

        public void Initialize()
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            var sql = @"
                CREATE TABLE IF NOT EXISTS MT103Messages (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Block1 TEXT,
                    Block2 TEXT,
                    Block3 TEXT,
                    Block5 TEXT,
                    Field20 TEXT,
                    Field23B TEXT,
                    Field32ADate TEXT,
                    Field32ACurrency TEXT,
                    Field32AAmount REAL,
                    Field50AccountNumber TEXT,
                    Field50Name TEXT,
                    Field50Address TEXT,
                    Field59AccountNumber TEXT,
                    Field59Name TEXT,
                    Field59Address TEXT,
                    Field70 TEXT,
                    Field71A TEXT,
                    CreatedAt TEXT NOT NULL,
                    RawMessage TEXT
                );";

            using var command = new SqliteCommand(sql, connection);
            command.ExecuteNonQuery();
        }
    }
}