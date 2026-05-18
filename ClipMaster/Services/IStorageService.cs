using System.Collections.Generic;
using ClipMaster.Models;

namespace ClipMaster.Services
{
    public interface IStorageService
    {
        int Insert(ClipboardItem item);
        List<ClipboardItem> GetRecent(int limit);
        List<ClipboardItem> Search(string query);
        ClipboardItem GetByHash(string hash);
        void ToggleFavorite(int id);
        void Delete(int id);
        void Cleanup(int maxDays);
        List<ClipboardItem> GetByType(ContentType type, int limit);
    }
}
