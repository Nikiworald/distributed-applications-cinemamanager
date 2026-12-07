using CinemaManager.Models;
using CinemaManager.Services;
using Xunit;

namespace CinemaManager.Tests;

public class ScreeningServiceTests
{
    [Fact]
    public async Task Save_MoreSeatsThanCapacity_ReturnsError()
    {
        var db = TestDb.Create();
        var movie = new Movie { Title = "Dune", Genre = "SciFi" };
        var hall = new Hall { Name = "Zala 1", Capacity = 50 };
        db.Movies.Add(movie);
        db.Halls.Add(hall);
        await db.SaveChangesAsync();

        var screening = new Screening { MovieId = movie.Id, HallId = hall.Id, AvailableSeats = 80 };
        var error = await new ScreeningService(db).SaveAsync(screening);

        Assert.NotNull(error);
        Assert.Empty(db.Screenings);
    }

    [Fact]
    public async Task Save_ValidSeats_SavesScreening()
    {
        var db = TestDb.Create();
        var movie = new Movie { Title = "Dune", Genre = "SciFi" };
        var hall = new Hall { Name = "Zala 1", Capacity = 50 };
        db.Movies.Add(movie);
        db.Halls.Add(hall);
        await db.SaveChangesAsync();

        var screening = new Screening { MovieId = movie.Id, HallId = hall.Id, AvailableSeats = 40 };
        var error = await new ScreeningService(db).SaveAsync(screening);

        Assert.Null(error);
        Assert.Single(db.Screenings);
    }
}
