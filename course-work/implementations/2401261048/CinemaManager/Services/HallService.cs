using CinemaManager.Data;
using CinemaManager.Models;
using Microsoft.EntityFrameworkCore;

namespace CinemaManager.Services;

public interface IHallService
{
    Task<List<Hall>> GetAllAsync();
    Task<PagedResult<Hall>> GetPageAsync(string? search, string? minCapacity, string? sort, int page);
    Task<Hall?> GetAsync(int id);
    Task SaveAsync(Hall hall);
    Task<bool> DeleteAsync(int id);   // false ако в залата има прожекции
}

public class HallService(AppDbContext db) : IHallService
{
    public async Task<List<Hall>> GetAllAsync()
    {
        return await db.Halls.AsNoTracking().OrderBy(h => h.Id).ToListAsync();
    }

    public async Task<PagedResult<Hall>> GetPageAsync(string? search, string? minCapacity, string? sort, int page)
    {
        IQueryable<Hall> q = db.Halls.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var s = search.Trim();
            q = q.Where(h => h.Name.Contains(s));
        }
        if (int.TryParse(minCapacity, out var min))
            q = q.Where(h => h.Capacity >= min);

        q = sort switch
        {
            "capacity_desc" => q.OrderByDescending(h => h.Capacity),
            "capacity" => q.OrderBy(h => h.Capacity),
            "floor" => q.OrderBy(h => h.Floor),
            _ => q.OrderBy(h => h.Name)
        };

        return await q.ToPagedAsync(page, PagerInfo.PageSize);
    }

    public async Task<Hall?> GetAsync(int id) => await db.Halls.FindAsync(id);

    public async Task SaveAsync(Hall hall)
    {
        if (hall.Id == 0) db.Halls.Add(hall); else db.Halls.Update(hall);
        await db.SaveChangesAsync();
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var hall = await db.Halls.FindAsync(id);
        if (hall == null) return true;
        if (await db.Screenings.AnyAsync(s => s.HallId == id)) return false;

        db.Halls.Remove(hall);
        await db.SaveChangesAsync();
        return true;
    }
}
