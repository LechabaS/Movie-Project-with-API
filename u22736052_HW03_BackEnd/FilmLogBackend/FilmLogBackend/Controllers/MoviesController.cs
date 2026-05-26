using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using FilmLogBackend.Services;
using FilmLogBackend.DTOs;

namespace FilmLogBackend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class MoviesController : ControllerBase
    {
        private readonly IOmdbService _omdbSvc;
        private readonly ILogger<MoviesController> _logger;

        public MoviesController(IOmdbService omdbSvc, ILogger<MoviesController> logger)
        {
            _omdbSvc = omdbSvc;
            _logger = logger;
        }

        //Search for a movie by the title from OMDB
        [HttpGet("search")]
        public async Task<IActionResult> SearchMovies([FromQuery] string title)
        {
            if (string.IsNullOrWhiteSpace(title))
            {
                return BadRequest(new { message = "Please provide a movie title" });
            }

            var results = await _omdbSvc.SearchMoviesByTitleAsync(title);

            //return empty array if no movies match search term
            if (results == null || results.Count == 0)
            {
                return Ok(new List<MovieDto>());
            }

            return Ok(results);
        }

        //Retrieve movie details according to the IMDB ID
        [HttpGet("{imdbId}")]
        public async Task<IActionResult> GetMovieDetails(string imdbId)
        {
            if (string.IsNullOrWhiteSpace(imdbId))
            {
                return BadRequest(new { message = "Invalid movie ID" });
            }

            var movieInfo = await _omdbSvc.GetMovieDetailsAsync(imdbId);

            if (movieInfo == null)
            {
                return NotFound(new { message = "Movie not found" });
            }

            return Ok(movieInfo);
        }
    }
}