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
    public class WatchedController : ControllerBase
    {
        private readonly IWatchedRepository _watchedRepo;
        private readonly IWatchlistRepository _watchlistRepo;
        private readonly ILogger<WatchedController> _logger;

        public WatchedController(IWatchedRepository watchedRepo, IWatchlistRepository watchlistRepo, ILogger<WatchedController> logger)
        {
            _watchedRepo = watchedRepo;
            _watchlistRepo = watchlistRepo;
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

        //Get all watched movies
        [HttpGet]
        public async Task<ActionResult<IEnumerable<WatchedItem>>> GetWatchedList()
        {
            var userId = GetCurrentUserId();
            var watchedMovies = await _watchedRepo.GetUserWatchedListAsync(userId);
            return Ok(watchedMovies);
        }

        //Remove movie from watchlist and add to watched
        [HttpPost]
        public async Task<IActionResult> MarkAsWatched([FromBody] MarkAsWatchedDto watchedInfo)
        {
            var userId = GetCurrentUserId();

            await _watchlistRepo.RemoveFromWatchlistAsync(userId, watchedInfo.ImdbId);

            var watchedEntry = new WatchedItem
            {
                UserId = userId,
                ImdbId = watchedInfo.ImdbId,
                Title = watchedInfo.Title,
                Year = watchedInfo.Year,
                Poster = watchedInfo.Poster,
                Actors = watchedInfo.Actors,
                Genre = watchedInfo.Genre,
                Plot = watchedInfo.Plot,
                Director = watchedInfo.Director,
                Runtime = watchedInfo.Runtime,
                Rated = watchedInfo.Rated,
                TimesWatched = 1,
                FirstWatchedAt = DateTime.UtcNow,
                LastWatchedAt = DateTime.UtcNow
            };

            await _watchedRepo.MarkAsWatchedAsync(watchedEntry);
            _logger.LogInformation("Marked as watched: {Title} for user {UserId}", watchedInfo.Title, userId);

            return Ok(new { message = "Movie marked as watched" });
        }

        //Update times watched counter
        [HttpPut("{imdbId}/times")]
        public async Task<IActionResult> UpdateTimesWatched(string imdbId, [FromBody] UpdateTimesWatchedDto updateData)
        {
            var userId = GetCurrentUserId();

            var updated = await _watchedRepo.UpdateTimesWatchedAsync(userId, imdbId, updateData.IncrementBy);
            if (!updated)
            {
                return NotFound(new { message = "Movie not found in your watched list" });
            }

            _logger.LogInformation("Times watched updated for: {ImdbId} for user {UserId}", imdbId, userId);
            return Ok(new { message = "Watch count updated" });
        }

        //Delete movie from watched
        [HttpDelete("{imdbId}")]
        public async Task<IActionResult> RemoveFromWatched(string imdbId)
        {
            var userId = GetCurrentUserId();

            var removed = await _watchedRepo.RemoveFromWatchedAsync(userId, imdbId);
            if (!removed)
            {
                return NotFound(new { message = "Movie not found in your watched list" });
            }

            _logger.LogInformation("Removed from watched list: {ImdbId} for user {UserId}", imdbId, userId);
            return NoContent();
        }
    }
}