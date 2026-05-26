using Microsoft.EntityFrameworkCore;
using FilmLogBackend.Data;
using FilmLogBackend.Models;

namespace FilmLogBackend.Repositories
{
    public class WatchedRepository : IWatchedRepository
    {
        private readonly ApplicationDbContext _context;

        public WatchedRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<WatchedItem>> GetUserWatchedListAsync(int userId)
        {
            return await _context.WatchedItems
                .Where(w => w.UserId == userId)
                .OrderByDescending(w => w.LastWatchedAt)
                .ToListAsync();
        }

        public async Task<WatchedItem?> GetWatchedItemAsync(int userId, string imdbId)
        {
            return await _context.WatchedItems
                .FirstOrDefaultAsync(w => w.UserId == userId && w.ImdbId == imdbId);
        }

        public async Task<WatchedItem> MarkAsWatchedAsync(WatchedItem item)
        {
            var existing = await GetWatchedItemAsync(item.UserId, item.ImdbId);

            if (existing != null)
            {
                existing.TimesWatched++;
                existing.LastWatchedAt = DateTime.UtcNow;
                _context.Entry(existing).State = EntityState.Modified;
            }
            else
            {
                _context.WatchedItems.Add(item);
            }

            await _context.SaveChangesAsync();
            return existing ?? item;
        }

        public async Task<bool> UpdateTimesWatchedAsync(int userId, string imdbId, int incrementBy)
        {
            var item = await GetWatchedItemAsync(userId, imdbId);
            if (item == null) return false;

            item.TimesWatched += incrementBy;
            item.LastWatchedAt = DateTime.UtcNow;
            _context.Entry(item).State = EntityState.Modified;

            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> ResetTimesWatchedAsync(int userId, string imdbId)
        {
            var item = await GetWatchedItemAsync(userId, imdbId);
            if (item == null) return false;

            item.TimesWatched = 0;
            _context.Entry(item).State = EntityState.Modified;

            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> RemoveFromWatchedAsync(int userId, string imdbId)
        {
            var item = await GetWatchedItemAsync(userId, imdbId);
            if (item == null) return false;

            _context.WatchedItems.Remove(item);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> IsInWatchedListAsync(int userId, string imdbId)
        {
            return await _context.WatchedItems
                .AnyAsync(w => w.UserId == userId && w.ImdbId == imdbId);
        }

        public async Task<Dictionary<string, int>> GetGenreStatisticsAsync(int userId)
        {
            var watchedItems = await _context.WatchedItems
                .Where(w => w.UserId == userId && !string.IsNullOrEmpty(w.Genre))
                .ToListAsync();

            var genreStats = new Dictionary<string, int>();

            foreach (var item in watchedItems)
            {
                var genres = item.Genre.Split(new[] { ", " }, StringSplitOptions.None);
                foreach (var genre in genres)
                {
                    if (!string.IsNullOrWhiteSpace(genre))
                    {
                        if (genreStats.ContainsKey(genre))
                            genreStats[genre] += item.TimesWatched;
                        else
                            genreStats[genre] = item.TimesWatched;
                    }
                }
            }

            return genreStats;
        }
    }
}