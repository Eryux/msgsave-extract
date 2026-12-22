using Microsoft.Data.Sqlite;
using System.Data;

namespace gpsave
{
    public sealed class Db : IDisposable
    {
        public const string DbFilename = "indexes.db";

        private readonly string _connectionString;

        private SqliteConnection _connection;

        public SqliteConnection Connection => _connection;

        public bool IsConnected => _connection != null && _connection.State == ConnectionState.Open;

        public Db(string dbPath = null)
        {
            if (string.IsNullOrWhiteSpace(dbPath))
            {
                dbPath = DbFilename;
            }

            _connectionString = new SqliteConnectionStringBuilder
            {
                DataSource = dbPath
            }.ToString();
        }

        public void Connect()
        {
            if (IsConnected)
            {
                return;
            }

            _connection?.Dispose();
            _connection = new SqliteConnection(_connectionString);
            _connection.Open();
        }

        public void Disconnect()
        {
            if (_connection == null)
            {
                return;
            }

            if (_connection.State != ConnectionState.Closed)
            {
                _connection.Close();
            }

            _connection.Dispose();
            _connection = null;
        }

        public void Initialize()
        {
            bool wasConnected = IsConnected;

            if (!wasConnected)
            {
                Connect();
            }

            using (SqliteCommand command = _connection.CreateCommand())
            {
                command.CommandText = """
                    CREATE TABLE IF NOT EXISTS catalog (
                        id INTEGER PRIMARY KEY AUTOINCREMENT,
                        product_id TEXT,
                        product_name TEXT,
                        product_kind TEXT,
                        package_name TEXT,
                        directory_path TEXT
                    );
                    """;
                command.ExecuteNonQuery();
            }

            if (!wasConnected)
            {
                Disconnect();
            }
        }

        public void Dispose()
        {
            Disconnect();
        }
    }
}
