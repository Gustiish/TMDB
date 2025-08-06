using TMDB.Models;

namespace TMDB
{
    public interface ITMDBService
    {
        Task<MovieDTO?> GetMovieListsAsync(string type);


    }
}
