namespace FilmLogBackend.DTOs
{
    public class MovieDto
    {
        public string ImdbID { get; set; } = string.Empty;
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