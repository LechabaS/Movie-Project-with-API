using Xunit;
using Moq;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using FilmLogBackend.Controllers;
using FilmLogBackend.Repositories;
using FilmLogBackend.DTOs;
using FilmLogBackend.Models;

namespace FilmLogBackend.Tests
{
    public class WatchedControllerTests
    {
        private ClaimsPrincipal CreateUserPrincipal(int userId)
        {
            var claims = new List<Claim> { new Claim(ClaimTypes.NameIdentifier, userId.ToString()) };
            var identity = new ClaimsIdentity(claims, "Test");
            return new ClaimsPrincipal(identity);
        }

        [Fact]
        public async Task GetWatchedList_ReturnsOk_WithUserWatchedList()
        {
            var mockWatchedRepo = new Mock<IWatchedRepository>();
            var mockWatchlistRepo = new Mock<IWatchlistRepository>();
            var mockLogger = new Mock<ILogger<WatchedController>>();

            var fakeWatched = new List<WatchedItem>
            {
                new WatchedItem { Id = 1, Title = "Inception", TimesWatched = 3 }
            };

            mockWatchedRepo.Setup(r => r.GetUserWatchedListAsync(1)).ReturnsAsync(fakeWatched);

            var controller = new WatchedController(mockWatchedRepo.Object, mockWatchlistRepo.Object, mockLogger.Object);
            controller.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext { User = CreateUserPrincipal(1) }
            };

            var response = await controller.GetWatchedList();

            var okResponse = Assert.IsType<OkObjectResult>(response.Result);
            Assert.Equal(200, okResponse.StatusCode);
        }

        [Fact]
        public async Task MarkAsWatched_ReturnsOk_WhenMovieMarked()
        {
            var mockWatchedRepo = new Mock<IWatchedRepository>();
            var mockWatchlistRepo = new Mock<IWatchlistRepository>();
            var mockLogger = new Mock<ILogger<WatchedController>>();

            var watchedInfo = new MarkAsWatchedDto { ImdbId = "tt1375666", Title = "Inception" };

            mockWatchlistRepo.Setup(r => r.RemoveFromWatchlistAsync(1, watchedInfo.ImdbId)).ReturnsAsync(true);
            mockWatchedRepo.Setup(r => r.MarkAsWatchedAsync(It.IsAny<WatchedItem>())).ReturnsAsync(new WatchedItem());

            var controller = new WatchedController(mockWatchedRepo.Object, mockWatchlistRepo.Object, mockLogger.Object);
            controller.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext { User = CreateUserPrincipal(1) }
            };

            var response = await controller.MarkAsWatched(watchedInfo);

            var okResponse = Assert.IsType<OkObjectResult>(response);
            Assert.Equal(200, okResponse.StatusCode);
        }

        [Fact]
        public async Task UpdateTimesWatched_ReturnsOk_WhenUpdated()
        {
            var mockWatchedRepo = new Mock<IWatchedRepository>();
            var mockWatchlistRepo = new Mock<IWatchlistRepository>();
            var mockLogger = new Mock<ILogger<WatchedController>>();

            var updateData = new UpdateTimesWatchedDto { IncrementBy = 1 };

            mockWatchedRepo.Setup(r => r.UpdateTimesWatchedAsync(1, "tt1375666", 1)).ReturnsAsync(true);

            var controller = new WatchedController(mockWatchedRepo.Object, mockWatchlistRepo.Object, mockLogger.Object);
            controller.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext { User = CreateUserPrincipal(1) }
            };

            var response = await controller.UpdateTimesWatched("tt1375666", updateData);

            var okResponse = Assert.IsType<OkObjectResult>(response);
            Assert.Equal(200, okResponse.StatusCode);
        }

        [Fact]
        public async Task UpdateTimesWatched_ReturnsNotFound_WhenMovieNotInWatched()
        {
            var mockWatchedRepo = new Mock<IWatchedRepository>();
            var mockWatchlistRepo = new Mock<IWatchlistRepository>();
            var mockLogger = new Mock<ILogger<WatchedController>>();

            var updateData = new UpdateTimesWatchedDto { IncrementBy = 1 };

            mockWatchedRepo.Setup(r => r.UpdateTimesWatchedAsync(1, "invalid123", 1)).ReturnsAsync(false);

            var controller = new WatchedController(mockWatchedRepo.Object, mockWatchlistRepo.Object, mockLogger.Object);
            controller.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext { User = CreateUserPrincipal(1) }
            };

            var response = await controller.UpdateTimesWatched("invalid123", updateData);

            Assert.IsType<NotFoundObjectResult>(response);
        }

        [Fact]
        public async Task RemoveFromWatched_ReturnsNoContent_WhenMovieRemoved()
        {
            var mockWatchedRepo = new Mock<IWatchedRepository>();
            var mockWatchlistRepo = new Mock<IWatchlistRepository>();
            var mockLogger = new Mock<ILogger<WatchedController>>();

            mockWatchedRepo.Setup(r => r.RemoveFromWatchedAsync(1, "tt1375666")).ReturnsAsync(true);

            var controller = new WatchedController(mockWatchedRepo.Object, mockWatchlistRepo.Object, mockLogger.Object);
            controller.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext { User = CreateUserPrincipal(1) }
            };

            var response = await controller.RemoveFromWatched("tt1375666");

            Assert.IsType<NoContentResult>(response);
        }

        [Fact]
        public async Task RemoveFromWatched_ReturnsNotFound_WhenMovieNotInWatched()
        {
            var mockWatchedRepo = new Mock<IWatchedRepository>();
            var mockWatchlistRepo = new Mock<IWatchlistRepository>();
            var mockLogger = new Mock<ILogger<WatchedController>>();

            mockWatchedRepo.Setup(r => r.RemoveFromWatchedAsync(1, "invalid123")).ReturnsAsync(false);

            var controller = new WatchedController(mockWatchedRepo.Object, mockWatchlistRepo.Object, mockLogger.Object);
            controller.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext { User = CreateUserPrincipal(1) }
            };

            var response = await controller.RemoveFromWatched("invalid123");

            Assert.IsType<NotFoundObjectResult>(response);
        }
    }
}