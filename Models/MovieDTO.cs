using System.Text.Json.Serialization;

namespace TMDB.Models
{
    public class MovieDTO
    {
        [JsonPropertyName("page")]
        public int Page { get; set; } = 0;
        [JsonPropertyName("results")]
        public Result[]? Results { get; set; }
        [JsonPropertyName("total_pages")]
        public int TotalPages { get; set; } = 0;
        [JsonPropertyName("total_results")]
        public int TotalResults { get; set; } = 0;
    }
}
