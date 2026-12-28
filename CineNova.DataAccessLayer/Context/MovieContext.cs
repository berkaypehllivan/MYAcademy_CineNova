using CineNova.EntityLayer.Entities;
using Microsoft.EntityFrameworkCore;

namespace CineNova.DataAccessLayer.Context;

public class MovieContext : DbContext
{
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlServer("Server=.\\SQLEXPRESS; initial catalog=CineNovaDb; integrated security=true; trust server certificate=true");
    }

    public DbSet<Category> Categories { get; set; }
    public DbSet<Movie> Movies { get; set; }
    public DbSet<Review> Reviews { get; set; }
    public DbSet<Actor> Actors { get; set; }
    public DbSet<Series> Serieses { get; set; }
}
