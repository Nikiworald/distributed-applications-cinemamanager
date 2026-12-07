using CinemaManager.Data;
using Microsoft.EntityFrameworkCore;

namespace CinemaManager.Tests;

// Помощен клас: нова празна база в паметта за всеки тест
public static class TestDb
{
    public static AppDbContext Create()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        return new AppDbContext(options);
    }
}
