using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using FilmLogBackend.DTOs;
using FilmLogBackend.Models;
using FilmLogBackend.Repositories;

namespace FilmLogBackend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class WatchlistController : ControllerBase
    {
        private readonly IWatchlistRepository _watchlistRepo;
        private readonly IUserRepository _userRepo;
        private readonly ILogger<WatchlistController> _logger;

        public WatchlistController(IWatchlistRepository watchlistRepo, IUserRepository userRepo, ILogger<WatchlistController> logger)
        {
            _watchlistRepo = watchlistRepo;
            _userRepo = userRepo;
            _logger = logger;
        }

        //Helps user login using token
        private int GetCurrentUserId()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userIdClaim))
            {
                userIdClaim = User.FindFirst("sub")?.Value;
            }
            return int.Parse(userIdClaim);
        }

        //retrieve all movies that was added to watchlist
        [HttpGet]
        public async Task<ActionResult<IEnumerable<WatchlistItem>>> GetWatchlist()
        {
            var userId = GetCurrentUserId();
            var myWatchlist = await _watchlistRepo.GetUserWatchlistAsync(userId);
            return Ok(myWatchlist);
        }

        //Add movie to watchlist
        [HttpPost]
        public async Task<IActionResult> AddToWatchlist([FromBody] AddToWatchlistDto movieData)
        {
            var userId = GetCurrentUserId();

            //Check if movie is already in in watchlist
            var alreadyExists = await _watchlistRepo.IsInWatchlistAsync(userId, movieData.ImdbId);
            if (alreadyExists)
            {
                return BadRequest(new { message = "This movie is already in your watchlist" });
            }

            var newEntry = new WatchlistItem
            {
                UserId = userId,
                ImdbId = movieData.ImdbId,
                Title = movieData.Title,
                Year = movieData.Year,
                Poster = movieData.Poster,
                Actors = movieData.Actors,
                Genre = movieData.Genre,
                Plot = movieData.Plot,
                Director = movieData.Director,
                Runtime = movieData.Runtime,
                Rated = movieData.Rated,
                AddedAt = DateTime.UtcNow
            };

            await _watchlistRepo.AddToWatchlistAsync(newEntry);
            _logger.LogInformation("Added to watchlist: {Title} for user {UserId}", movieData.Title, userId);

            return Ok(new { message = "Movie added to your watchlist" });
        }

        //Remove movie from watchlist
        [HttpDelete("{imdbId}")]
        public async Task<IActionResult> RemoveFromWatchlist(string imdbId)
        {
            var userId = GetCurrentUserId();

            var removed = await _watchlistRepo.RemoveFromWatchlistAsync(userId, imdbId);
            if (!removed)
            {
                return NotFound(new { message = "Movie not found in your watchlist" });
            }

            _logger.LogInformation("Removed from watchlist: {ImdbId} for user {UserId}", imdbId, userId);
            return NoContent();
        }
    }
}