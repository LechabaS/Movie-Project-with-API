using System.Text.Json;
using FilmLogBackend.DTOs;

namespace FilmLogBackend.Services
{
    public class OmdbService : IOmdbService
    {
        private readonly HttpClient _httpClient;
        private readonly string _apiKey;
        private readonly ILogger<OmdbService> _logger;

        public OmdbService(HttpClient httpClient, IConfiguration configuration, ILogger<OmdbService> logger)
        {
            _httpClient = httpClient;
            _apiKey = configuration["OmdbApi:ApiKey"] ?? throw new InvalidOperationException("OMDb API Key is missing");
            _httpClient.BaseAddress = new Uri(configuration["OmdbApi:BaseUrl"] ?? "http://www.omdbapi.com/");
            _logger = logger;
        }

        public async Task<List<MovieDto>> SearchMoviesByTitleAsync(string title)
        {
            try
            {
                var response = await _httpClient.GetAsync($"?s={Uri.EscapeDataString(title)}&apikey={_apiKey}&type=movie");

                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogWarning("OMDb search failed with status: {StatusCode}", response.StatusCode);
                    return new List<MovieDto>();
                }

                var jsonResponse = await response.Content.ReadAsStringAsync();
                using var document = JsonDocument.Parse(jsonResponse);
                var root = document.RootElement;

                if (root.TryGetProperty("Search", out var searchResults))
                {
                    var movies = new List<MovieDto>();
                    foreach (var item in searchResults.EnumerateArray())
                    {
                        movies.Add(new MovieDto
                        {
                            ImdbID = item.GetProperty("imdbID").GetString() ?? string.Empty,
                            Title = item.GetProperty("Title").GetString() ?? string.Empty,
                            Year = item.GetProperty("Year").GetString() ?? string.Empty,
                            Poster = item.GetProperty("Poster").GetString() ?? string.Empty
                        });
                    }
                    return movies;
                }

                return new List<MovieDto>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error searching movies with title: {Title}", title);
                return new List<MovieDto>();
            }
        }

        public async Task<MovieDto?> GetMovieDetailsAsync(string imdbId)
        {
            try
            {
                var response = await _httpClient.GetAsync($"?i={imdbId}&apikey={_apiKey}&plot=full");

                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogWarning("OMDb details fetch failed for ID: {ImdbId}", imdbId);
                    return null;
                }

                var jsonResponse = await response.Content.ReadAsStringAsync();
                using var document = JsonDocument.Parse(jsonResponse);
                var root = document.RootElement;

                if (root.TryGetProperty("Response", out var responseProp) && responseProp.GetString() == "True")
                {
                    return new MovieDto
                    {
                        ImdbID = root.GetProperty("imdbID").GetString() ?? string.Empty,
                        Title = root.GetProperty("Title").GetString() ?? string.Empty,
                        Year = root.GetProperty("Year").GetString() ?? string.Empty,
                        Poster = root.GetProperty("Poster").GetString() ?? string.Empty,
                        Actors = root.GetProperty("Actors").GetString() ?? string.Empty,
                        Genre = root.GetProperty("Genre").GetString() ?? string.Empty,
                        Plot = root.GetProperty("Plot").GetString() ?? string.Empty,
                        Director = root.GetProperty("Director").GetString() ?? string.Empty,
                        Runtime = root.GetProperty("Runtime").GetString() ?? string.Empty,
                        Rated = root.GetProperty("Rated").GetString() ?? string.Empty
                    };
                }

                return null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching movie details for ID: {ImdbId}", imdbId);
                return null;
            }
        }
    }
}