using System.ComponentModel.DataAnnotations;

namespace FilmLogBackend.Models
{
    public class User
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string PasswordHash { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public virtual ICollection<WatchlistItem> Watchlist { get; set; } = new List<WatchlistItem>();
        public virtual ICollection<WatchedItem> WatchedList { get; set; } = new List<WatchedItem>();
    }
}