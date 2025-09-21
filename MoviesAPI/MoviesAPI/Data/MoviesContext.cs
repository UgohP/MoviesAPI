using Microsoft.EntityFrameworkCore;
using MoviesAPI.Entities;

namespace MoviesAPI.Data
{
    public class MoviesContext(DbContextOptions<MoviesContext> options) : DbContext(options)
    {
        public DbSet<Movie> Movies { get; set; }
        public DbSet<Genre> Genres { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Genre>().HasData(
                new Genre { Id = 1, Name = "Action" },
                new Genre { Id = 2, Name = "Comedy" },
                new Genre { Id = 3, Name = "Sci-Fi" }
            );

            modelBuilder.Entity<Movie>().HasData(
                new Movie
                {
                    Id = 1,
                    Name = "Inception",
                    Price = 45m,
                    ReleaseDate = new DateOnly(2010, 7, 16),
                    GenreId = 3
                },
                new Movie
                {
                    Id = 2,
                    Name = "Avengers",
                    Price = 50m,
                    ReleaseDate = new DateOnly(2012, 5, 4),
                    GenreId = 1
                },
                new Movie
                {
                    Id = 3,
                    Name = "Hangover",
                    Price = 30m,
                    ReleaseDate = new DateOnly(2009, 6, 5),
                    GenreId = 2
                }
            );
        }
    }
}
