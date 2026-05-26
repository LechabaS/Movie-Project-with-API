using FilmLogBackend.Models;

namespace FilmLogBackend.Repositories
{
    public interface IWatchedRepository
    {
        Task<List<WatchedItem>> GetUserWatchedListAsync(int userId);
        Task<WatchedItem?> GetWatchedItemAsync(int userId, string imdbId);
        Task<WatchedItem> MarkAsWatchedAsync(WatchedItem item);
        Task<bool> UpdateTimesWatchedAsync(int userId, string imdbId, int incrementBy);
        Task<bool> ResetTimesWatchedAsync(int userId, string imdbId);
        Task<bool> RemoveFromWatchedAsync(int userId, string imdbId);
        Task<bool> IsInWatchedListAsync(int userId, string imdbId);
        Task<Dictionary<string, int>> GetGenreStatisticsAsync(int userId);
    }
}