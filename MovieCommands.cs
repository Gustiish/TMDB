using Cocona;
using TMDB.Models;

namespace TMDB
{
    public class MovieCommands
    {
        private readonly ITMDBService _service;
        public MovieCommands(ITMDBService service)
        {

            _service = service;
        }
        [Command("tmdb")]
        public async Task ShowData(string type)
        {
            MovieDTO? movie = await _service.GetMovieAsync(type);

            if (movie == null)
            {
                Console.WriteLine("Error, no movie returned");
            }
            else
            {
                Console.WriteLine($"Displaying top 5 {type} movies.");
                Console.WriteLine("--------------------------------");
                for (int i = 0; i < 5; i++)
                {
                    Console.WriteLine($"{i + 1}");
                    Console.WriteLine($"Title: {movie.Results![i].Title}");
                    Console.WriteLine();
                }
            }


        }
    }
}

