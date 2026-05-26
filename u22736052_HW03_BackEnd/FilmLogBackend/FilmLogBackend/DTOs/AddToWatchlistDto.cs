using System.ComponentModel.DataAnnotations;

namespace FilmLogBackend.DTOs
{
    public class AddToWatchlistDto
    {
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
    }
}