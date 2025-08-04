using Cocona;
using Cocona.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace TMDB
{
    internal class Program
    {
        static async Task Main(string[] args)
        {

            CoconaAppBuilder builder = CoconaApp.CreateBuilder();
            builder.Logging.AddFilter("System.Net.Http", LogLevel.Warning);
            builder.Services.AddHttpClient();
            builder.Services.AddSingleton<ITMDBService, TMDBService>();
            builder.Configuration.AddJsonFile("appsettings.json", true, true);

            var app = builder.Build();
            app.AddCommand("ping", () => Console.WriteLine("Pong!"));
            app.AddCommands<MovieCommands>();
            await app.RunAsync();


        }
    }
}
