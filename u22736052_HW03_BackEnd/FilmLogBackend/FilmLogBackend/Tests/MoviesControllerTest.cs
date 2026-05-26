using Xunit;
using Moq;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using FilmLogBackend.Controllers;
using FilmLogBackend.Services;
using FilmLogBackend.DTOs;

namespace FilmLogBackend.Tests
{
    public class MoviesControllerTests
    {
        [Fact]
        public async Task SearchMovies_ReturnsOk_WhenMoviesFound()
        {
            var mockOmdbSvc = new Mock<IOmdbService>();
            var mockLogger = new Mock<ILogger<MoviesController>>();

            var fakeMovies = new List<MovieDto>
            {
                new MovieDto { ImdbID = "tt123", Title = "Inception", Year = "2010" }
            };

            mockOmdbSvc.Setup(s => s.SearchMoviesByTitleAsync("Inception")).ReturnsAsync(fakeMovies);

            var controller = new MoviesController(mockOmdbSvc.Object, mockLogger.Object);

            var response = await controller.SearchMovies("Inception");

            var okResponse = Assert.IsType<OkObjectResult>(response);
            Assert.Equal(200, okResponse.StatusCode);
        }

        [Fact]
        public async Task SearchMovies_ReturnsOkWithEmptyList_WhenNoMovies()
        {
            var mockOmdbSvc = new Mock<IOmdbService>();
            var mockLogger = new Mock<ILogger<MoviesController>>();

            mockOmdbSvc.Setup(s => s.SearchMoviesByTitleAsync("NoMovieHere")).ReturnsAsync(new List<MovieDto>());

            var controller = new MoviesController(mockOmdbSvc.Object, mockLogger.Object);

            var response = await controller.SearchMovies("NoMovieHere");

            var okResponse = Assert.IsType<OkObjectResult>(response);
            Assert.Equal(200, okResponse.StatusCode);
            var movies = Assert.IsType<List<MovieDto>>(okResponse.Value);
            Assert.Empty(movies);
        }

        [Fact]
        public async Task SearchMovies_ReturnsBadRequest_WhenEmptyTitle()
        {
            var mockOmdbSvc = new Mock<IOmdbService>();
            var mockLogger = new Mock<ILogger<MoviesController>>();

            var controller = new MoviesController(mockOmdbSvc.Object, mockLogger.Object);

            var response = await controller.SearchMovies("");

            var badResponse = Assert.IsType<BadRequestObjectResult>(response);
            Assert.Equal(400, badResponse.StatusCode);
        }

        [Fact]
        public async Task GetMovieDetails_ReturnsOk_WhenMovieExists()
        {
            var mockOmdbSvc = new Mock<IOmdbService>();
            var mockLogger = new Mock<ILogger<MoviesController>>();

            var fakeMovie = new MovieDto { ImdbID = "tt1375666", Title = "Inception", Year = "2010" };

            mockOmdbSvc.Setup(s => s.GetMovieDetailsAsync("tt1375666")).ReturnsAsync(fakeMovie);

            var controller = new MoviesController(mockOmdbSvc.Object, mockLogger.Object);

            var response = await controller.GetMovieDetails("tt1375666");

            var okResponse = Assert.IsType<OkObjectResult>(response);
            Assert.Equal(200, okResponse.StatusCode);
        }

        [Fact]
        public async Task GetMovieDetails_ReturnsNotFound_WhenMovieMissing()
        {
            var mockOmdbSvc = new Mock<IOmdbService>();
            var mockLogger = new Mock<ILogger<MoviesController>>();

            mockOmdbSvc.Setup(s => s.GetMovieDetailsAsync("invalid123")).ReturnsAsync((MovieDto)null);

            var controller = new MoviesController(mockOmdbSvc.Object, mockLogger.Object);

            var response = await controller.GetMovieDetails("invalid123");

            var notFoundResponse = Assert.IsType<NotFoundObjectResult>(response);
            Assert.Equal(404, notFoundResponse.StatusCode);
        }
    }
}