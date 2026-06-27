using BulgariaLandmarks.Core.Models;
using Microsoft.EntityFrameworkCore;

namespace BulgariaLandmarks.Data;

public class BulgariaLandmarksDbContext(DbContextOptions<BulgariaLandmarksDbContext> options) : DbContext(options)
{
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Region> Regions => Set<Region>();
    public DbSet<Landmark> Landmarks => Set<Landmark>();
    public DbSet<RoutePlan> RoutePlans => Set<RoutePlan>();
    public DbSet<FavoritePlace> FavoritePlaces => Set<FavoritePlace>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Category>().HasIndex(x => x.Name).IsUnique();
        modelBuilder.Entity<Region>().HasIndex(x => x.Name).IsUnique();
        modelBuilder.Entity<Landmark>().HasIndex(x => x.Name).IsUnique();
        modelBuilder.Entity<FavoritePlace>().HasIndex(x => x.PlanNumber).IsUnique();

        modelBuilder.Entity<Landmark>()
            .HasOne(x => x.Category)
            .WithMany(x => x.Landmarks)
            .HasForeignKey(x => x.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Landmark>()
            .HasOne(x => x.Region)
            .WithMany(x => x.Landmarks)
            .HasForeignKey(x => x.RegionId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<FavoritePlace>()
            .HasOne(x => x.Landmark)
            .WithMany(x => x.Favorites)
            .HasForeignKey(x => x.LandmarkId)
            .OnDelete(DeleteBehavior.Restrict);

        LandmarksSeed.Configure(modelBuilder);
    }
}
