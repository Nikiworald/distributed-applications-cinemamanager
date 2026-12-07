namespace CinemaManager.Models;

public class PagerInfo
{
    public const int PageSize = 5;
    public int Page { get; set; } = 1;
    public int TotalPages { get; set; } = 1;
    public string? Search { get; set; }
    public string? Filter { get; set; }
    public string? Sort { get; set; }
    public string SearchLabel { get; set; } = "Търсене";
    public string FilterLabel { get; set; } = "Филтър";
    public Dictionary<string, string> SortOptions { get; set; } = new();
    /// <summary>true за регистриран потребител (ниво 1+): търсене, сортиране, странициране.</summary>
    public bool Advanced { get; set; }
}

public class ListViewModel<T> : PagerInfo
{
    public List<T> Items { get; set; } = new();

    public void SetItems(IEnumerable<T> source, int page)
    {
        var list = source.ToList();
        if (!Advanced) { Items = list; return; }
        TotalPages = Math.Max(1, (int)Math.Ceiling(list.Count / (double)PageSize));
        Page = Math.Clamp(page, 1, TotalPages);
        Items = list.Skip((Page - 1) * PageSize).Take(PageSize).ToList();
    }
}
