using Microsoft.EntityFrameworkCore;
using FilmLogBackend.Data;
using FilmLogBackend.Models;

namespace FilmLogBackend.Repositories
{
    public class WatchlistRepository : IWatchlistRepository
    {
        private readonly ApplicationDbContext _context;

        public WatchlistRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<WatchlistItem>> GetUserWatchlistAsync(int userId)
        {
            return await _context.WatchlistItems
                .Where(w => w.UserId == userId)
                .OrderByDescending(w => w.AddedAt)
                .ToListAsync();
        }

        public async Task<WatchlistItem?> GetWatchlistItemAsync(int userId, string imdbId)
        {
            return await _context.WatchlistItems
                .FirstOrDefaultAsync(w => w.UserId == userId && w.ImdbId == imdbId);
        }

        public async Task<WatchlistItem> AddToWatchlistAsync(WatchlistItem item)
        {
            _context.WatchlistItems.Add(item);
            await _context.SaveChangesAsync();
            return item;
        }

        public async Task<bool> RemoveFromWatchlistAsync(int userId, string imdbId)
        {
            var item = await GetWatchlistItemAsync(userId, imdbId);
            if (item == null) return false;

            _context.WatchlistItems.Remove(item);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> IsInWatchlistAsync(int userId, string imdbId)
        {
            return await _context.WatchlistItems
                .AnyAsync(w => w.UserId == userId && w.ImdbId == imdbId);
        }

        public async Task<int> GetWatchlistCountAsync(int userId)
        {
            return await _context.WatchlistItems.CountAsync(w => w.UserId == userId);
        }
    }
}