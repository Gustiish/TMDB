using Microsoft.Extensions.Configuration;
using System.Net.Http.Headers;
using System.Text.Json;
using TMDB.Models;

namespace TMDB
{
    public class TMDBService : ITMDBService
    {
        private readonly HttpClient _client;
        private readonly string? AccessToken;
        public TMDBService(IHttpClientFactory factory, IConfiguration config)
        {
            AccessToken = config["TMDB:ApiKey"] ?? throw new InvalidOperationException("Invalid accesstoken");

            _client = factory.CreateClient();
            _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", AccessToken);
            _client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        }

        public async Task<MovieDTO?> GetMovieAsync(string type)
        {
            HttpResponseMessage response = await _client.GetAsync($"https://api.themoviedb.org/3/movie/{type}");
            if (!response.IsSuccessStatusCode)
                throw new Exception($"Api failed to request {response.StatusCode}");


            string content = await response.Content.ReadAsStringAsync();
            var options = new JsonSerializerOptions() { WriteIndented = true };
            MovieDTO? movie = JsonSerializer.Deserialize<MovieDTO>(content, options) ?? null;

            if (movie != null)
            {
                return movie;
            }
            return null;
        }


    }
}
