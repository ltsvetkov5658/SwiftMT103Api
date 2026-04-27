using Microsoft.Data.Sqlite;
using SwiftMT103Api2.Models;
using SwiftMT103Api2.Repositories.Interfaces;

namespace SwiftMT103Api2.Repositories
{
    public class MT103Repository : IMT103Repository
    {
        private readonly string _connectionString;

        public MT103Repository(string connectionString)
        {
            _connectionString = connectionString;
        }

        public async Task<int> SaveAsync(MT103Message message)
        {
            using var connection = new SqliteConnection(_connectionString);
            await connection.OpenAsync();

            var sql = @"
                INSERT INTO MT103Messages (
                    Block1, Block2, Block3, Block5,
                    Field20, Field23B,
                    Field32ADate, Field32ACurrency, Field32AAmount,
                    Field50AccountNumber, Field50Name, Field50Address,
                    Field59AccountNumber, Field59Name, Field59Address,
                    Field70, Field71A,
                    CreatedAt, RawMessage
                ) VALUES (
                    @Block1, @Block2, @Block3, @Block5,
                    @Field20, @Field23B,
                    @Field32ADate, @Field32ACurrency, @Field32AAmount,
                    @Field50AccountNumber, @Field50Name, @Field50Address,
                    @Field59AccountNumber, @Field59Name, @Field59Address,
                    @Field70, @Field71A,
                    @CreatedAt, @RawMessage
                );
                SELECT last_insert_rowid();";

            using var command = new SqliteCommand(sql, connection);

            command.Parameters.AddWithValue("@Block1", message.Block1 ?? (object)DBNull.Value);
            command.Parameters.AddWithValue("@Block2", message.Block2 ?? (object)DBNull.Value);
            command.Parameters.AddWithValue("@Block3", message.Block3 ?? (object)DBNull.Value);
            command.Parameters.AddWithValue("@Block5", message.Block5 ?? (object)DBNull.Value);
            command.Parameters.AddWithValue("@Field20", message.Field20 ?? (object)DBNull.Value);
            command.Parameters.AddWithValue("@Field23B", message.Field23B ?? (object)DBNull.Value);
            command.Parameters.AddWithValue("@Field32ADate", message.Field32ADate?.ToString("yyyy-MM-dd") ?? (object)DBNull.Value);
            command.Parameters.AddWithValue("@Field32ACurrency", message.Field32ACurrency ?? (object)DBNull.Value);
            command.Parameters.AddWithValue("@Field32AAmount", message.Field32AAmount ?? (object)DBNull.Value);
            command.Parameters.AddWithValue("@Field50AccountNumber", message.Field50AccountNumber ?? (object)DBNull.Value);
            command.Parameters.AddWithValue("@Field50Name", message.Field50Name ?? (object)DBNull.Value);
            command.Parameters.AddWithValue("@Field50Address", message.Field50Address ?? (object)DBNull.Value);
            command.Parameters.AddWithValue("@Field59AccountNumber", message.Field59AccountNumber ?? (object)DBNull.Value);
            command.Parameters.AddWithValue("@Field59Name", message.Field59Name ?? (object)DBNull.Value);
            command.Parameters.AddWithValue("@Field59Address", message.Field59Address ?? (object)DBNull.Value);
            command.Parameters.AddWithValue("@Field70", message.Field70 ?? (object)DBNull.Value);
            command.Parameters.AddWithValue("@Field71A", message.Field71A ?? (object)DBNull.Value);
            command.Parameters.AddWithValue("@CreatedAt", message.CreatedAt.ToString("yyyy-MM-dd HH:mm:ss"));
            command.Parameters.AddWithValue("@RawMessage", message.RawMessage ?? (object)DBNull.Value);

            var result = await command.ExecuteScalarAsync();
            return Convert.ToInt32(result);
        }

        public async Task<MT103Message?> GetByIdAsync(int id)
        {
            using var connection = new SqliteConnection(_connectionString);
            await connection.OpenAsync();

            var sql = "SELECT * FROM MT103Messages WHERE Id = @Id";
            using var command = new SqliteCommand(sql, connection);
            command.Parameters.AddWithValue("@Id", id);

            using var reader = await command.ExecuteReaderAsync();
            if (!await reader.ReadAsync()) return null;

            return MapToModel(reader);
        }

        public async Task<IEnumerable<MT103Message>> GetAllAsync()
        {
            using var connection = new SqliteConnection(_connectionString);
            await connection.OpenAsync();

            var sql = "SELECT * FROM MT103Messages";
            using var command = new SqliteCommand(sql, connection);
            using var reader = await command.ExecuteReaderAsync();

            var messages = new List<MT103Message>();
            while (await reader.ReadAsync())
            {
                messages.Add(MapToModel(reader));
            }
            return messages;
        }

        private MT103Message MapToModel(SqliteDataReader reader)
        {
            return new MT103Message
            {
                Id = Convert.ToInt32(reader["Id"]),
                Block1 = reader["Block1"] as string,
                Block2 = reader["Block2"] as string,
                Block3 = reader["Block3"] as string,
                Block5 = reader["Block5"] as string,
                Field20 = reader["Field20"] as string,
                Field23B = reader["Field23B"] as string,
                Field32ADate = reader["Field32ADate"] as string != null
                    ? DateTime.Parse(reader["Field32ADate"].ToString()!)
                    : null,
                Field32ACurrency = reader["Field32ACurrency"] as string,
                Field32AAmount = reader["Field32AAmount"] == DBNull.Value ? null : Convert.ToDecimal(reader["Field32AAmount"]),
                Field50AccountNumber = reader["Field50AccountNumber"] as string,
                Field50Name = reader["Field50Name"] as string,
                Field50Address = reader["Field50Address"] as string,
                Field59AccountNumber = reader["Field59AccountNumber"] as string,
                Field59Name = reader["Field59Name"] as string,
                Field59Address = reader["Field59Address"] as string,
                Field70 = reader["Field70"] as string,
                Field71A = reader["Field71A"] as string,
                CreatedAt = DateTime.Parse(reader["CreatedAt"].ToString()!),
                RawMessage = reader["RawMessage"] as string
            };
        }
    }
}