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
    public class WatchlistControllerTests
    {
        private ClaimsPrincipal CreateUserPrincipal(int userId)
        {
            var claims = new List<Claim> { new Claim(ClaimTypes.NameIdentifier, userId.ToString()) };
            var identity = new ClaimsIdentity(claims, "Test");
            return new ClaimsPrincipal(identity);
        }

        [Fact]
        public async Task GetWatchlist_ReturnsOk_WithUserWatchlist()
        {
            var mockWatchlistRepo = new Mock<IWatchlistRepository>();
            var mockUserRepo = new Mock<IUserRepository>();
            var mockLogger = new Mock<ILogger<WatchlistController>>();

            var fakeWatchlist = new List<WatchlistItem>
            {
                new WatchlistItem { Id = 1, Title = "Inception", ImdbId = "tt1375666" }
            };

            mockWatchlistRepo.Setup(r => r.GetUserWatchlistAsync(1)).ReturnsAsync(fakeWatchlist);

            var controller = new WatchlistController(mockWatchlistRepo.Object, mockUserRepo.Object, mockLogger.Object);
            controller.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext { User = CreateUserPrincipal(1) }
            };

            var response = await controller.GetWatchlist();

            var okResponse = Assert.IsType<OkObjectResult>(response.Result);
            Assert.Equal(200, okResponse.StatusCode);
        }

        [Fact]
        public async Task AddToWatchlist_ReturnsBadRequest_WhenMovieAlreadyExists()
        {
            var mockWatchlistRepo = new Mock<IWatchlistRepository>();
            var mockUserRepo = new Mock<IUserRepository>();
            var mockLogger = new Mock<ILogger<WatchlistController>>();

            var movieData = new AddToWatchlistDto { ImdbId = "tt1375666", Title = "Inception" };

            mockWatchlistRepo.Setup(r => r.IsInWatchlistAsync(1, movieData.ImdbId)).ReturnsAsync(true);

            var controller = new WatchlistController(mockWatchlistRepo.Object, mockUserRepo.Object, mockLogger.Object);
            controller.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext { User = CreateUserPrincipal(1) }
            };

            var response = await controller.AddToWatchlist(movieData);

            var badResponse = Assert.IsType<BadRequestObjectResult>(response);
            Assert.Equal(400, badResponse.StatusCode);
        }

        [Fact]
        public async Task AddToWatchlist_ReturnsOk_WhenMovieAdded()
        {
            var mockWatchlistRepo = new Mock<IWatchlistRepository>();
            var mockUserRepo = new Mock<IUserRepository>();
            var mockLogger = new Mock<ILogger<WatchlistController>>();

            var movieData = new AddToWatchlistDto { ImdbId = "tt1375666", Title = "Inception" };

            mockWatchlistRepo.Setup(r => r.IsInWatchlistAsync(1, movieData.ImdbId)).ReturnsAsync(false);
            mockWatchlistRepo.Setup(r => r.AddToWatchlistAsync(It.IsAny<WatchlistItem>())).ReturnsAsync(new WatchlistItem());

            var controller = new WatchlistController(mockWatchlistRepo.Object, mockUserRepo.Object, mockLogger.Object);
            controller.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext { User = CreateUserPrincipal(1) }
            };

            var response = await controller.AddToWatchlist(movieData);

            var okResponse = Assert.IsType<OkObjectResult>(response);
            Assert.Equal(200, okResponse.StatusCode);
        }

        [Fact]
        public async Task RemoveFromWatchlist_ReturnsNoContent_WhenMovieRemoved()
        {
            var mockWatchlistRepo = new Mock<IWatchlistRepository>();
            var mockUserRepo = new Mock<IUserRepository>();
            var mockLogger = new Mock<ILogger<WatchlistController>>();

            mockWatchlistRepo.Setup(r => r.RemoveFromWatchlistAsync(1, "tt1375666")).ReturnsAsync(true);

            var controller = new WatchlistController(mockWatchlistRepo.Object, mockUserRepo.Object, mockLogger.Object);
            controller.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext { User = CreateUserPrincipal(1) }
            };

            var response = await controller.RemoveFromWatchlist("tt1375666");

            Assert.IsType<NoContentResult>(response);
        }

        [Fact]
        public async Task RemoveFromWatchlist_ReturnsNotFound_WhenMovieNotInWatchlist()
        {
            var mockWatchlistRepo = new Mock<IWatchlistRepository>();
            var mockUserRepo = new Mock<IUserRepository>();
            var mockLogger = new Mock<ILogger<WatchlistController>>();

            mockWatchlistRepo.Setup(r => r.RemoveFromWatchlistAsync(1, "invalid123")).ReturnsAsync(false);

            var controller = new WatchlistController(mockWatchlistRepo.Object, mockUserRepo.Object, mockLogger.Object);
            controller.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext { User = CreateUserPrincipal(1) }
            };

            var response = await controller.RemoveFromWatchlist("invalid123");

            Assert.IsType<NotFoundObjectResult>(response);
        }
    }
}