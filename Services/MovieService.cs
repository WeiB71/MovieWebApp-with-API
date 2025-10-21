using MovieWebApp.Models;

namespace MovieWebApp.Services
{
    public class MovieService
    {
        private readonly HttpClient _httpClient;
        private readonly string _baseUrl;

        public MovieService(HttpClient httpClient, IConfiguration configuration)
        {
            _httpClient = httpClient;
            var rootUrl = configuration["ApiSettings:BaseUrl"]
                ?? throw new ArgumentNullException("API base URL not found in configuration.");

            _baseUrl = $"{rootUrl}movies"; // now consistent for all methods
        }

        public async Task<List<Movie>> GetAllAsync()
        {
            return await _httpClient.GetFromJsonAsync<List<Movie>>(_baseUrl) ?? new();
        }

        public async Task<Movie?> GetByIdAsync(int id)
        {
            return await _httpClient.GetFromJsonAsync<Movie>($"{_baseUrl}/{id}");
        }

        public async Task<bool> AddAsync(Movie movie)
        {
            var response = await _httpClient.PostAsJsonAsync(_baseUrl, movie);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var response = await _httpClient.DeleteAsync($"{_baseUrl}/{id}");
            return response.IsSuccessStatusCode;
        }
    }
}
