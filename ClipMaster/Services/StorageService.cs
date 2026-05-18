using System;
using System.Collections.Generic;
using System.Data.SQLite;
using ClipMaster.Models;
using ClipMaster.Data;

namespace ClipMaster.Services
{
    public class StorageService : IStorageService
    {
        private readonly DatabaseManager _db;

        public StorageService(DatabaseManager db)
        {
            _db = db;
        }

        public int Insert(ClipboardItem item)
        {
            using (var conn = _db.GetConnection())
            {
                conn.Open();
                using (var cmd = new SQLiteCommand(@"
                    INSERT INTO clipboard_items (content_type, content_text, content_path, thumbnail_path, content_hash, source_app, is_favorite, is_deleted, created_at, updated_at)
                    VALUES (@type, @text, @path, @thumb, @hash, @source, @fav, 0, @created, @updated);
                    SELECT last_insert_rowid();",
                    conn))
                {
                    cmd.Parameters.AddWithValue("@type", (int)item.ContentType);
                    cmd.Parameters.AddWithValue("@text", (object)item.ContentText ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@path", (object)item.ContentPath ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@thumb", (object)item.ThumbnailPath ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@hash", item.ContentHash);
                    cmd.Parameters.AddWithValue("@source", (object)item.SourceApp ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@fav", item.IsFavorite ? 1 : 0);
                    cmd.Parameters.AddWithValue("@created", item.CreatedAt.ToString("o"));
                    cmd.Parameters.AddWithValue("@updated", item.UpdatedAt.ToString("o"));
                    return Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
        }

        public List<ClipboardItem> GetRecent(int limit)
        {
            return QueryItems("WHERE is_deleted = 0 ORDER BY created_at DESC LIMIT @limit",
                new Dictionary<string, object> { { "@limit", limit } });
        }

        public List<ClipboardItem> Search(string query)
        {
            return QueryItems("WHERE is_deleted = 0 AND content_text IS NOT NULL AND content_text LIKE @query ORDER BY created_at DESC LIMIT 200",
                new Dictionary<string, object> { { "@query", $"%{query}%" } });
        }

        public ClipboardItem GetByHash(string hash)
        {
            var items = QueryItems("WHERE content_hash = @hash AND is_deleted = 0 LIMIT 1",
                new Dictionary<string, object> { { "@hash", hash } });
            return items.Count > 0 ? items[0] : null;
        }

        public void ToggleFavorite(int id)
        {
            ExecuteNonQuery("UPDATE clipboard_items SET is_favorite = 1 - is_favorite, updated_at = @now WHERE id = @id",
                new Dictionary<string, object> { { "@id", id }, { "@now", DateTime.UtcNow.ToString("o") } });
        }

        public void Delete(int id)
        {
            ExecuteNonQuery("UPDATE clipboard_items SET is_deleted = 1, updated_at = @now WHERE id = @id",
                new Dictionary<string, object> { { "@id", id }, { "@now", DateTime.UtcNow.ToString("o") } });
        }

        public void Cleanup(int maxDays)
        {
            ExecuteNonQuery(@"
                UPDATE clipboard_items SET is_deleted = 1
                WHERE is_favorite = 0
                  AND is_deleted = 0
                  AND created_at < @cutoff",
                new Dictionary<string, object> { { "@cutoff", DateTime.UtcNow.AddDays(-maxDays).ToString("o") } });
        }

        public List<ClipboardItem> GetByType(ContentType type, int limit)
        {
            return QueryItems("WHERE content_type = @type AND is_deleted = 0 ORDER BY created_at DESC LIMIT @limit",
                new Dictionary<string, object> { { "@type", (int)type }, { "@limit", limit } });
        }

        private List<ClipboardItem> QueryItems(string where, Dictionary<string, object> parameters)
        {
            using (var conn = _db.GetConnection())
            {
                conn.Open();
                string sql = $"SELECT * FROM clipboard_items {where}";
                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    foreach (var p in parameters)
                        cmd.Parameters.AddWithValue(p.Key, p.Value);
                    return ReadItems(cmd);
                }
            }
        }

        private List<ClipboardItem> ReadItems(SQLiteCommand cmd)
        {
            var result = new List<ClipboardItem>();
            using (var reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    result.Add(new ClipboardItem
                    {
                        Id = Convert.ToInt32(reader["id"]),
                        ContentType = (ContentType)Convert.ToInt32(reader["content_type"]),
                        ContentText = reader["content_text"] as string,
                        ContentPath = reader["content_path"] as string,
                        ThumbnailPath = reader["thumbnail_path"] as string,
                        ContentHash = reader["content_hash"] as string,
                        SourceApp = reader["source_app"] as string,
                        IsFavorite = Convert.ToInt32(reader["is_favorite"]) == 1,
                        IsDeleted = Convert.ToInt32(reader["is_deleted"]) == 1,
                        CreatedAt = DateTime.Parse(reader["created_at"].ToString()),
                        UpdatedAt = DateTime.Parse(reader["updated_at"].ToString())
                    });
                }
            }
            return result;
        }

        private void ExecuteNonQuery(string sql, Dictionary<string, object> parameters)
        {
            using (var conn = _db.GetConnection())
            {
                conn.Open();
                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    foreach (var p in parameters)
                        cmd.Parameters.AddWithValue(p.Key, p.Value);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}
