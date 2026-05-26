using FilmLogBackend.DTOs;

namespace FilmLogBackend.Services
{
    public interface IOmdbService
    {
        Task<List<MovieDto>> SearchMoviesByTitleAsync(string title);
        Task<MovieDto?> GetMovieDetailsAsync(string imdbId);
    }
}