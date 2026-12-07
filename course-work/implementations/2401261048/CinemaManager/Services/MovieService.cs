using CinemaManager.Data;
using CinemaManager.Models;
using Microsoft.EntityFrameworkCore;

namespace CinemaManager.Services;

public interface IMovieService
{
    Task<List<Movie>> GetAllAsync();
    Task<PagedResult<Movie>> GetPageAsync(string? search, string? genre, string? sort, int page);
    Task<Movie?> GetAsync(int id);
    Task SaveAsync(Movie movie);
    Task<bool> DeleteAsync(int id);   // false ако филмът има прожекции
}

public class MovieService(AppDbContext db) : IMovieService
{
    public async Task<List<Movie>> GetAllAsync()
    {
        return await db.Movies.AsNoTracking().OrderBy(m => m.Id).ToListAsync();
    }

    public async Task<PagedResult<Movie>> GetPageAsync(string? search, string? genre, string? sort, int page)
    {
        IQueryable<Movie> q = db.Movies.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var s = search.Trim();
            q = q.Where(m => m.Title.Contains(s));
        }
        if (!string.IsNullOrWhiteSpace(genre))
        {
            var g = genre.Trim();
            q = q.Where(m => m.Genre.Contains(g));
        }

        q = sort switch
        {
            "title_desc" => q.OrderByDescending(m => m.Title),
            "rating_desc" => q.OrderByDescending(m => m.Rating),
            "rating" => q.OrderBy(m => m.Rating),
            "date_desc" => q.OrderByDescending(m => m.ReleaseDate),
            "duration" => q.OrderBy(m => m.DurationMinutes),
            _ => q.OrderBy(m => m.Title)
        };

        return await q.ToPagedAsync(page, PagerInfo.PageSize);
    }

    public async Task<Movie?> GetAsync(int id) => await db.Movies.FindAsync(id);

    public async Task SaveAsync(Movie movie)
    {
        if (movie.Id == 0) db.Movies.Add(movie); else db.Movies.Update(movie);
        await db.SaveChangesAsync();
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var movie = await db.Movies.FindAsync(id);
        if (movie == null) return true;
        if (await db.Screenings.AnyAsync(s => s.MovieId == id)) return false;

        db.Movies.Remove(movie);
        await db.SaveChangesAsync();
        return true;
    }
}
