using System;
using System.Data.SQLite;
using System.IO;

namespace ClipMaster.Data
{
    public class DatabaseManager
    {
        private readonly string _connectionString;

        public DatabaseManager(string dbPath)
        {
            _connectionString = $"Data Source={dbPath};Version=3;";
        }

        public void EnsureCreated()
        {
            string dir = Path.GetDirectoryName(_connectionString.Replace("Data Source=", "").Split(';')[0]);
            if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
                Directory.CreateDirectory(dir);

            using (var conn = new SQLiteConnection(_connectionString))
            {
                conn.Open();
                using (var cmd = new SQLiteCommand(@"
                    CREATE TABLE IF NOT EXISTS clipboard_items (
                        id              INTEGER PRIMARY KEY AUTOINCREMENT,
                        content_type    INTEGER NOT NULL,
                        content_text    TEXT,
                        content_path    TEXT,
                        thumbnail_path  TEXT,
                        content_hash    TEXT NOT NULL,
                        source_app      TEXT,
                        is_favorite     INTEGER DEFAULT 0,
                        is_deleted      INTEGER DEFAULT 0,
                        created_at      TEXT NOT NULL,
                        updated_at      TEXT NOT NULL
                    );
                    CREATE INDEX IF NOT EXISTS idx_items_created_at ON clipboard_items(created_at DESC);
                    CREATE INDEX IF NOT EXISTS idx_items_type        ON clipboard_items(content_type);
                    CREATE INDEX IF NOT EXISTS idx_items_favorite    ON clipboard_items(is_favorite);
                    CREATE INDEX IF NOT EXISTS idx_items_hash        ON clipboard_items(content_hash);
                ", conn))
                {
                    cmd.ExecuteNonQuery();
                }

                // FTS5 not available in System.Data.SQLite bundle — use LIKE queries instead
            }
        }

        public SQLiteConnection GetConnection()
        {
            return new SQLiteConnection(_connectionString);
        }
    }
}
