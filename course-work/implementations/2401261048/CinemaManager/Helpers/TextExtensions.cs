namespace CinemaManager.Helpers;

public static class TextExtensions
{
    public static bool Has(this string? source, string? term) =>
        string.IsNullOrWhiteSpace(term) ||
        (source ?? "").Contains(term.Trim(), StringComparison.OrdinalIgnoreCase);
}
