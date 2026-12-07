using CinemaManager.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace CinemaManager.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : IdentityDbContext<IdentityUser>(options)
{
    public DbSet<Movie> Movies => Set<Movie>();
    public DbSet<Hall> Halls => Set<Hall>();
    public DbSet<Screening> Screenings => Set<Screening>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        base.OnModelCreating(b);
        b.Entity<Screening>().HasOne(s => s.Movie).WithMany(m => m.Screenings)
            .HasForeignKey(s => s.MovieId).OnDelete(DeleteBehavior.Restrict);
        b.Entity<Screening>().HasOne(s => s.Hall).WithMany(h => h.Screenings)
            .HasForeignKey(s => s.HallId).OnDelete(DeleteBehavior.Restrict);
    }
}
