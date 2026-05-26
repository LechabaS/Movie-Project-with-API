using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FilmLogBackend.Models
{
    public class WatchedItem
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int UserId { get; set; }

        [Required]
        public string ImdbId { get; set; } = string.Empty;

        [Required]
        public string Title { get; set; } = string.Empty;

        public string Year { get; set; } = string.Empty;

        public string Poster { get; set; } = string.Empty;

        public string Actors { get; set; } = string.Empty;

        public string Genre { get; set; } = string.Empty;

        public string Plot { get; set; } = string.Empty;

        public string Director { get; set; } = string.Empty;

        public string Runtime { get; set; } = string.Empty;

        public string Rated { get; set; } = string.Empty;

        public int TimesWatched { get; set; } = 1;

        public DateTime FirstWatchedAt { get; set; } = DateTime.UtcNow;

        public DateTime? LastWatchedAt { get; set; }

        [ForeignKey("UserId")]
        public virtual User? User { get; set; }
    }
}