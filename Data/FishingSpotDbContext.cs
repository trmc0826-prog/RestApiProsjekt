using Microsoft.EntityFrameworkCore;
using FishingSpotAPI.Model;

// Namespace = grupperer og organiserer klasser i C#. FishingSpotAPI er prosjektet, Data er gruppen for database-relatert kode.
namespace FishingSpotAPI.Data;

public class FishingSpotDbContext : DbContext
{
    //Konstruktør - mottar databaseinnstillinger (options) og sender dem videre til DbContext med base(options).
    public FishingSpotDbContext(DbContextOptions<FishingSpotDbContext> options) : base(options)
    {
        
    }
    public DbSet<FishingSpot> FishingSpots { get; set; }
}