using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace SmurfGame.Data
{
    public class SmurfGameContextFactory : IDesignTimeDbContextFactory<SmurfGameContext>
    {
        public SmurfGameContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<SmurfGameContext>();
            optionsBuilder.UseSqlServer(
                "Server=(localdb)\\mssqllocaldb;Database=SmurfGameDb;Trusted_Connection=True;MultipleActiveResultSets=true"
            );

            return new SmurfGameContext(optionsBuilder.Options);
        }
    }
}
