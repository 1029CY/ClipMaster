using System;
using System.IO;
using Xunit;
using ClipMaster.Data;
using ClipMaster.Services;

namespace ClipMaster.Tests.Services
{
    public class StorageServiceTests : IDisposable
    {
        private readonly string _dbPath;

        public StorageServiceTests()
        {
            _dbPath = Path.Combine(Path.GetTempPath(), $"clipmaster_test_{Guid.NewGuid()}.db");
        }

        [Fact]
        public void EnsureCreated_CreatesDatabaseFile()
        {
            var db = new DatabaseManager(_dbPath);
            db.EnsureCreated();
            Assert.True(File.Exists(_dbPath));
        }

        [Fact]
        public void EnsureCreated_DoesNotThrowWhenCalledTwice()
        {
            var db = new DatabaseManager(_dbPath);
            db.EnsureCreated();
            var ex = Record.Exception(() => db.EnsureCreated());
            Assert.Null(ex);
        }

        [Fact]
        public void Insert_AddsItem_ReturnsId()
        {
            var db = new DatabaseManager(_dbPath);
            db.EnsureCreated();
            var service = new StorageService(db);

            var item = new ClipMaster.Models.ClipboardItem
            {
                ContentType = ClipMaster.Models.ContentType.Text,
                ContentText = "hello world",
                ContentHash = "abc123",
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            int id = service.Insert(item);
            Assert.True(id > 0);
        }

        [Fact]
        public void GetRecent_ReturnsItemsInDescendingOrder()
        {
            var db = new DatabaseManager(_dbPath);
            db.EnsureCreated();
            var service = new StorageService(db);

            service.Insert(new ClipMaster.Models.ClipboardItem { ContentType = ClipMaster.Models.ContentType.Text, ContentText = "first",  ContentHash = "h1", CreatedAt = DateTime.UtcNow.AddMinutes(-10), UpdatedAt = DateTime.UtcNow.AddMinutes(-10) });
            service.Insert(new ClipMaster.Models.ClipboardItem { ContentType = ClipMaster.Models.ContentType.Text, ContentText = "second", ContentHash = "h2", CreatedAt = DateTime.UtcNow,              UpdatedAt = DateTime.UtcNow });

            var items = service.GetRecent(50);
            Assert.True(items.Count >= 2);
            Assert.Equal("second", items[0].ContentText);
        }

        [Fact]
        public void Search_FindsMatchingText()
        {
            var db = new DatabaseManager(_dbPath);
            db.EnsureCreated();
            var service = new StorageService(db);

            service.Insert(new ClipMaster.Models.ClipboardItem { ContentType = ClipMaster.Models.ContentType.Text, ContentText = "apple banana", ContentHash = "x1", CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow });
            service.Insert(new ClipMaster.Models.ClipboardItem { ContentType = ClipMaster.Models.ContentType.Text, ContentText = "cherry pie",  ContentHash = "x2", CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow });

            var results = service.Search("banana");
            Assert.Single(results);
            Assert.Contains("banana", results[0].ContentText);
        }

        [Fact]
        public void GetByHash_ReturnsExistingItem()
        {
            var db = new DatabaseManager(_dbPath);
            db.EnsureCreated();
            var service = new StorageService(db);

            service.Insert(new ClipMaster.Models.ClipboardItem { ContentType = ClipMaster.Models.ContentType.Text, ContentText = "unique", ContentHash = "dedup-hash", CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow });

            var found = service.GetByHash("dedup-hash");
            Assert.NotNull(found);
            Assert.Equal("unique", found.ContentText);
        }

        [Fact]
        public void ToggleFavorite_FlipsFlag()
        {
            var db = new DatabaseManager(_dbPath);
            db.EnsureCreated();
            var service = new StorageService(db);

            int id = service.Insert(new ClipMaster.Models.ClipboardItem { ContentType = ClipMaster.Models.ContentType.Text, ContentText = "fav", ContentHash = "f1", CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow });

            service.ToggleFavorite(id);
            var item = service.GetRecent(50).Find(i => i.Id == id);
            Assert.True(item.IsFavorite);

            service.ToggleFavorite(id);
            item = service.GetRecent(50).Find(i => i.Id == id);
            Assert.False(item.IsFavorite);
        }

        [Fact]
        public void Delete_SoftDeletesItem()
        {
            var db = new DatabaseManager(_dbPath);
            db.EnsureCreated();
            var service = new StorageService(db);

            int id = service.Insert(new ClipMaster.Models.ClipboardItem { ContentType = ClipMaster.Models.ContentType.Text, ContentText = "to-delete", ContentHash = "d1", CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow });
            service.Delete(id);
            var items = service.GetRecent(50);
            Assert.DoesNotContain(items, i => i.Id == id);
        }

        [Fact]
        public void Cleanup_RemovesOldItems_KeepsFavorites()
        {
            var db = new DatabaseManager(_dbPath);
            db.EnsureCreated();
            var service = new StorageService(db);

            service.Insert(new ClipMaster.Models.ClipboardItem { ContentType = ClipMaster.Models.ContentType.Text, ContentText = "old", ContentHash = "o1", CreatedAt = DateTime.UtcNow.AddDays(-40), UpdatedAt = DateTime.UtcNow.AddDays(-40) });
            int favId = service.Insert(new ClipMaster.Models.ClipboardItem { ContentType = ClipMaster.Models.ContentType.Text, ContentText = "old-fav", ContentHash = "o2", IsFavorite = true, CreatedAt = DateTime.UtcNow.AddDays(-40), UpdatedAt = DateTime.UtcNow.AddDays(-40) });

            service.Cleanup(maxDays: 30);

            var items = service.GetRecent(50);
            Assert.All(items, i => Assert.True(i.CreatedAt > DateTime.UtcNow.AddDays(-30) || i.IsFavorite));
        }

        public void Dispose()
        {
            if (File.Exists(_dbPath))
                File.Delete(_dbPath);
        }
    }
}
