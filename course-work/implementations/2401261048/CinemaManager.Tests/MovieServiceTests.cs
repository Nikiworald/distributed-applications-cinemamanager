using CinemaManager.Models;
using CinemaManager.Services;
using Xunit;

namespace CinemaManager.Tests;

public class MovieServiceTests
{
    [Fact]
    public async Task Search_ByTitle_ReturnsOnlyMatchingMovies()
    {
        var db = TestDb.Create();
        db.Movies.Add(new Movie { Title = "Dune", Genre = "SciFi" });
        db.Movies.Add(new Movie { Title = "Amelie", Genre = "Comedy" });
        await db.SaveChangesAsync();

        var result = await new MovieService(db).GetPageAsync("Dune", null, null, 1);

        Assert.Single(result.Items);
        Assert.Equal("Dune", result.Items[0].Title);
    }

    [Fact]
    public async Task Paging_SevenMovies_FirstPageHasFive()
    {
        var db = TestDb.Create();
        for (int i = 1; i <= 7; i++)
            db.Movies.Add(new Movie { Title = "Movie " + i, Genre = "Drama" });
        await db.SaveChangesAsync();

        var result = await new MovieService(db).GetPageAsync(null, null, null, 1);

        Assert.Equal(5, result.Items.Count);
        Assert.Equal(2, result.TotalPages);
    }

    [Fact]
    public async Task Sort_ByRatingDesc_PutsBestMovieFirst()
    {
        var db = TestDb.Create();
        db.Movies.Add(new Movie { Title = "A", Genre = "Drama", Rating = 5 });
        db.Movies.Add(new Movie { Title = "B", Genre = "Drama", Rating = 9 });
        await db.SaveChangesAsync();

        var result = await new MovieService(db).GetPageAsync(null, null, "rating_desc", 1);

        Assert.Equal("B", result.Items[0].Title);
    }

    [Fact]
    public async Task Delete_MovieWithScreening_ReturnsFalse()
    {
        var db = TestDb.Create();
        var movie = new Movie { Title = "Dune", Genre = "SciFi" };
        var hall = new Hall { Name = "Zala 1" };
        db.Screenings.Add(new Screening { Movie = movie, Hall = hall });
        await db.SaveChangesAsync();

        var deleted = await new MovieService(db).DeleteAsync(movie.Id);

        Assert.False(deleted);
        Assert.Equal(1, db.Movies.Count());
    }

    [Fact]
    public async Task Delete_MovieWithoutScreenings_RemovesIt()
    {
        var db = TestDb.Create();
        var movie = new Movie { Title = "Dune", Genre = "SciFi" };
        db.Movies.Add(movie);
        await db.SaveChangesAsync();

        var deleted = await new MovieService(db).DeleteAsync(movie.Id);

        Assert.True(deleted);
        Assert.Empty(db.Movies);
    }
}
