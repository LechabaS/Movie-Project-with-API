using FilmLogBackend.Models;

namespace FilmLogBackend.Repositories
{
    public interface IWatchlistRepository
    {
        Task<List<WatchlistItem>> GetUserWatchlistAsync(int userId);
        Task<WatchlistItem?> GetWatchlistItemAsync(int userId, string imdbId);
        Task<WatchlistItem> AddToWatchlistAsync(WatchlistItem item);
        Task<bool> RemoveFromWatchlistAsync(int userId, string imdbId);
        Task<bool> IsInWatchlistAsync(int userId, string imdbId);
        Task<int> GetWatchlistCountAsync(int userId);
    }
}