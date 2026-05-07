using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using SmurfGame.Data;
using SmurfGame;

namespace SmurfGame
{
    internal static class Program
    {
        public static IServiceProvider ServiceProvider { get; private set; }

        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // Configure dependency injection and DbContext
            var services = new ServiceCollection();
            
            services.AddDbContext<SmurfGameContext>(options =>
                options.UseSqlServer(
                    "Server=(localdb)\\mssqllocaldb;Database=SmurfGameDb;Trusted_Connection=True;MultipleActiveResultSets=true"
                ));

            ServiceProvider = services.BuildServiceProvider();

            using (var scope = ServiceProvider.CreateScope())
            {
                var context = scope.ServiceProvider.GetRequiredService<SmurfGameContext>();
                SmurfGameSeeder.InitializeAsync(context).GetAwaiter().GetResult();
            }

            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
            Application.Run(new MainForm());
        }
    }
}