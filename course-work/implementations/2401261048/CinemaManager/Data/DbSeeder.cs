using CinemaManager.Models;
using Microsoft.AspNetCore.Identity;

namespace CinemaManager.Data;
//populates the db with test data
public static class DbSeeder
{
    public static async Task SeedAsync(IServiceProvider sp)
    {
        var db = sp.GetRequiredService<AppDbContext>();
        var roles = sp.GetRequiredService<RoleManager<IdentityRole>>();
        var users = sp.GetRequiredService<UserManager<IdentityUser>>();

        foreach (var r in new[] { Roles.Admin, Roles.User })
            if (!await roles.RoleExistsAsync(r)) await roles.CreateAsync(new IdentityRole(r));
        // This is only here for the sake of testing/demo. 
        async Task AddUser(string email, string pass, string role)
        {
            if (await users.FindByEmailAsync(email) != null) return;
            var u = new IdentityUser { UserName = email, Email = email, EmailConfirmed = true };
            await users.CreateAsync(u, pass);
            await users.AddToRoleAsync(u, role);
        }
        await AddUser("admin@cinema.bg", "Admin123", Roles.Admin);
        await AddUser("user@cinema.bg", "User123", Roles.User);

        if (db.Movies.Any()) return;

        var movies = new[]
        {
            new Movie { Title = "Интерстелар", Genre = "Фантастика", DurationMinutes = 169, Rating = 8.7, ReleaseDate = new(2014, 11, 7), Description = "Екип астронавти търси нов дом за човечеството." },
            new Movie { Title = "Кръстникът", Genre = "Драма", DurationMinutes = 175, Rating = 9.2, ReleaseDate = new(1972, 3, 24), Description = "Сага за мафиотско семейство." },
            new Movie { Title = "Отвъд облаците", Genre = "Анимация", DurationMinutes = 98, Rating = 7.4, ReleaseDate = new(2023, 6, 1) },
            new Movie { Title = "Тъмният рицар", Genre = "Екшън", DurationMinutes = 152, Rating = 9.0, ReleaseDate = new(2008, 7, 18) },
            new Movie { Title = "Дюн", Genre = "Фантастика", DurationMinutes = 155, Rating = 8.0, ReleaseDate = new(2021, 10, 22) },
            new Movie { Title = "Криминале", Genre = "Криминален", DurationMinutes = 154, Rating = 8.9, ReleaseDate = new(1994, 10, 14) },
            new Movie { Title = "Амели", Genre = "Комедия", DurationMinutes = 122, Rating = 8.3, ReleaseDate = new(2001, 4, 25) },
            new Movie { Title = "Матрицата", Genre = "Фантастика", DurationMinutes = 136, Rating = 8.7, ReleaseDate = new(1999, 3, 31), IsActive = false },
        };
        var halls = new[]
        {
            new Hall { Name = "Зала 1", Capacity = 150, Floor = 1, Has3D = true, ExtraFee = 3, Description = "Голяма зала с 3D" },
            new Hall { Name = "Зала 2", Capacity = 80, Floor = 1, Has3D = false, ExtraFee = 0 },
            new Hall { Name = "VIP зала", Capacity = 30, Floor = 2, Has3D = false, ExtraFee = 8, Description = "Кожени кресла и сервиз" },
        };
        db.Movies.AddRange(movies);
        db.Halls.AddRange(halls);
        await db.SaveChangesAsync();

        var start = DateTime.Today.AddDays(1);
        db.Screenings.AddRange(
            new Screening { Movie = movies[0], Hall = halls[0], StartTime = start.AddHours(18), TicketPrice = 14, Language = "Английски", HasSubtitles = true, AvailableSeats = 120 },
            new Screening { Movie = movies[1], Hall = halls[1], StartTime = start.AddHours(20), TicketPrice = 11, Language = "Английски", HasSubtitles = true, AvailableSeats = 60 },
            new Screening { Movie = movies[2], Hall = halls[1], StartTime = start.AddHours(15), TicketPrice = 9, Language = "Български", HasSubtitles = false, AvailableSeats = 80 },
            new Screening { Movie = movies[3], Hall = halls[0], StartTime = start.AddDays(1).AddHours(19), TicketPrice = 14, Language = "Английски", HasSubtitles = true, AvailableSeats = 100 },
            new Screening { Movie = movies[4], Hall = halls[2], StartTime = start.AddDays(1).AddHours(21), TicketPrice = 22, Language = "Английски", HasSubtitles = true, AvailableSeats = 25 },
            new Screening { Movie = movies[6], Hall = halls[1], StartTime = start.AddDays(2).AddHours(17), TicketPrice = 10, Language = "Френски", HasSubtitles = true, AvailableSeats = 70 });
        await db.SaveChangesAsync();
    }
}
