using System;
using System.Collections.Generic;
using Moq;
using Xunit;
using ClipMaster.Models;
using ClipMaster.Services;
using ClipMaster.ViewModels;

namespace ClipMaster.Tests.ViewModels
{
    public class MainViewModelTests
    {
        [Fact]
        public void SearchText_UpdatesFilteredItems()
        {
            var mockStorage = new Mock<IStorageService>();
            var items = new List<ClipboardItem>
            {
                new ClipboardItem { Id = 1, ContentType = ContentType.Text, ContentText = "apple", CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
                new ClipboardItem { Id = 2, ContentType = ContentType.Text, ContentText = "banana", CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
                new ClipboardItem { Id = 3, ContentType = ContentType.Text, ContentText = "apple pie", CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow }
            };
            mockStorage.Setup(s => s.GetRecent(500)).Returns(items);
            mockStorage.Setup(s => s.Search("apple")).Returns(
                items.FindAll(i => i.ContentText.Contains("apple")));

            var mockClipboard = new Mock<IClipboardService>();
            var vm = new MainViewModel(mockStorage.Object, mockClipboard.Object);

            Assert.Equal(3, vm.FilteredItems.Count);

            vm.SearchText = "apple";
            vm.SearchCommand.Execute(null);

            Assert.Equal(2, vm.FilteredItems.Count);
        }

        [Fact]
        public void PasteCommand_SetsClipboardText()
        {
            var mockStorage = new Mock<IStorageService>();
            mockStorage.Setup(s => s.GetRecent(500)).Returns(new List<ClipboardItem>());
            var mockClipboard = new Mock<IClipboardService>();

            var vm = new MainViewModel(mockStorage.Object, mockClipboard.Object);
            var item = new ClipboardItem { ContentType = ContentType.Text, ContentText = "hello" };

            vm.PasteCommand.Execute(item);

            mockClipboard.Verify(c => c.SetText("hello"), Times.Once);
        }

        [Fact]
        public void DeleteCommand_RemovesItemAndRefreshes()
        {
            var mockStorage = new Mock<IStorageService>();
            var items = new List<ClipboardItem>
            {
                new ClipboardItem { Id = 1, ContentType = ContentType.Text, ContentText = "keep", CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
                new ClipboardItem { Id = 2, ContentType = ContentType.Text, ContentText = "delete-me", CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow }
            };
            mockStorage.Setup(s => s.GetRecent(500)).Returns(items);
            var mockClipboard = new Mock<IClipboardService>();

            var vm = new MainViewModel(mockStorage.Object, mockClipboard.Object);
            Assert.Equal(2, vm.FilteredItems.Count);

            vm.DeleteCommand.Execute(items[1]);

            mockStorage.Verify(s => s.Delete(2), Times.Once);
        }

        [Fact]
        public void ToggleFavoriteCommand_FlipsAndRefreshes()
        {
            var mockStorage = new Mock<IStorageService>();
            mockStorage.Setup(s => s.GetRecent(500)).Returns(new List<ClipboardItem>());
            var mockClipboard = new Mock<IClipboardService>();

            var vm = new MainViewModel(mockStorage.Object, mockClipboard.Object);
            var item = new ClipboardItem { Id = 1, ContentType = ContentType.Text, ContentText = "fav", IsFavorite = false };

            vm.ToggleFavoriteCommand.Execute(item);

            mockStorage.Verify(s => s.ToggleFavorite(1), Times.Once);
        }
    }
}
