using TMDB.Models;

namespace TMDB
{
    public interface ITMDBService
    {
        Task<MovieDTO?> GetMovieAsync(string type);
    }
}
