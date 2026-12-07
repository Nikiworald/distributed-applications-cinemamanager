using CinemaManager.Data;
using CinemaManager.Models;

namespace CinemaManager.Services;

public interface IUserService
{
    Task<PagedResult<UserRow>> GetPageAsync(string? search, string? role, string? sort, int page);
}

public class UserService(AppDbContext db) : IUserService
{
    public async Task<PagedResult<UserRow>> GetPageAsync(string? search, string? role, string? sort, int page)
    {
        // потребител + роля с една заявка (вместо отделна заявка за всеки потребител)
        var q = from u in db.Users
                join ur in db.UserRoles on u.Id equals ur.UserId into userRoles
                from ur in userRoles.DefaultIfEmpty()
                join r in db.Roles on ur.RoleId equals r.Id into roles
                from r in roles.DefaultIfEmpty()
                select new UserRow
                {
                    Id = u.Id,
                    Email = u.Email ?? "",
                    Role = r == null ? "—" : (r.Name ?? "—")
                };

        if (!string.IsNullOrWhiteSpace(search))
        {
            var s = search.Trim();
            q = q.Where(x => x.Email.Contains(s));
        }
        if (!string.IsNullOrWhiteSpace(role))
        {
            var rl = role.Trim();
            q = q.Where(x => x.Role.Contains(rl));
        }

        q = sort switch
        {
            "email_desc" => q.OrderByDescending(x => x.Email),
            "role" => q.OrderBy(x => x.Role).ThenBy(x => x.Email),
            _ => q.OrderBy(x => x.Email)
        };

        return await q.ToPagedAsync(page, PagerInfo.PageSize);
    }
}
