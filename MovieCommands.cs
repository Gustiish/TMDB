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
        public async Task GetMovieLists([Argument] string type, [Argument] int? movieCount)
        {
            MovieDTO? movie = await _service.GetMovieListsAsync(type);
            if (movieCount == null || movieCount <= 0)
                movieCount = 5;

            if (movieCount >= 20)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Only a maximum of 20 movies can be displayed!");
                movieCount = 20;
            }


            if (movie == null)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Error, no movie returned");
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"Displaying top {movieCount} {type} movies.");
                Console.WriteLine("--------------------------------");
                for (int i = 0; i < movieCount; i++)
                {
                    Console.WriteLine($"{i + 1}");
                    Console.WriteLine($"Title: {movie.Results![i].Title}");
                    Console.WriteLine();
                }
            }
            Console.ForegroundColor = ConsoleColor.White;
        }

    }
}

