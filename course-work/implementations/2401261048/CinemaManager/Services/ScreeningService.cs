using CinemaManager.Data;
using CinemaManager.Models;
using Microsoft.EntityFrameworkCore;

namespace CinemaManager.Services;

public interface IScreeningService
{
    Task<List<Screening>> GetAllAsync();
    Task<PagedResult<Screening>> GetPageAsync(string? movie, string? hallOrLanguage, string? sort, int page);
    Task<Screening?> GetAsync(int id);
    Task<string?> SaveAsync(Screening screening);   // връща текст на грешка или null ако е ок
    Task DeleteAsync(int id);
}

public class ScreeningService(AppDbContext db) : IScreeningService
{
    public async Task<List<Screening>> GetAllAsync()
    {
        return await db.Screenings.AsNoTracking()
            .Include(s => s.Movie).Include(s => s.Hall)
            .OrderBy(s => s.Id).ToListAsync();
    }

    public async Task<PagedResult<Screening>> GetPageAsync(string? movie, string? hallOrLanguage, string? sort, int page)
    {
        IQueryable<Screening> q = db.Screenings.AsNoTracking()
            .Include(s => s.Movie).Include(s => s.Hall);

        if (!string.IsNullOrWhiteSpace(movie))
        {
            var m = movie.Trim();
            q = q.Where(s => s.Movie!.Title.Contains(m));
        }
        if (!string.IsNullOrWhiteSpace(hallOrLanguage))
        {
            var f = hallOrLanguage.Trim();
            q = q.Where(s => s.Hall!.Name.Contains(f) || s.Language.Contains(f));
        }

        q = sort switch
        {
            "start_desc" => q.OrderByDescending(s => s.StartTime),
            "price" => q.OrderBy(s => s.TicketPrice),
            "price_desc" => q.OrderByDescending(s => s.TicketPrice),
            "movie" => q.OrderBy(s => s.Movie!.Title),
            _ => q.OrderBy(s => s.StartTime)
        };

        return await q.ToPagedAsync(page, PagerInfo.PageSize);
    }

    public async Task<Screening?> GetAsync(int id) => await db.Screenings.FindAsync(id);

    public async Task<string?> SaveAsync(Screening screening)
    {
        // свободните места не може да са повече от капацитета на залата
        var hall = await db.Halls.FindAsync(screening.HallId);
        if (hall != null && screening.AvailableSeats > hall.Capacity)
            return $"Свободните места не може да надвишават капацитета на залата ({hall.Capacity}).";

        if (screening.Id == 0) db.Screenings.Add(screening); else db.Screenings.Update(screening);
        await db.SaveChangesAsync();
        return null;
    }

    public async Task DeleteAsync(int id)
    {
        var screening = await db.Screenings.FindAsync(id);
        if (screening == null) return;
        db.Screenings.Remove(screening);
        await db.SaveChangesAsync();
    }
}
