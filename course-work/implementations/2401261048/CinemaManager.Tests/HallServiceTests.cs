using CinemaManager.Models;
using CinemaManager.Services;
using Xunit;

namespace CinemaManager.Tests;

public class HallServiceTests
{
    [Fact]
    public async Task Filter_MinCapacity_SkipsSmallHalls()
    {
        var db = TestDb.Create();
        db.Halls.Add(new Hall { Name = "Mala", Capacity = 30 });
        db.Halls.Add(new Hall { Name = "Golyama", Capacity = 150 });
        await db.SaveChangesAsync();

        var result = await new HallService(db).GetPageAsync(null, "100", null, 1);

        Assert.Single(result.Items);
        Assert.Equal("Golyama", result.Items[0].Name);
    }
}
