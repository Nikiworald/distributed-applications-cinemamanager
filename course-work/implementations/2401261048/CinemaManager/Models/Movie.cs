using System.ComponentModel.DataAnnotations;

namespace CinemaManager.Models;

public class Movie
{
    public int Id { get; set; }

    [Required, StringLength(100)]
    [Display(Name = "Заглавие")]
    public string Title { get; set; } = "";

    [StringLength(1000)]
    [Display(Name = "Описание")]
    public string? Description { get; set; }

    [Required, StringLength(50)]
    [Display(Name = "Жанр")]
    public string Genre { get; set; } = "";

    [Range(1, 600)]
    [Display(Name = "Продължителност (мин)")]
    public int DurationMinutes { get; set; } = 90;

    [Range(0, 10)]
    [Display(Name = "Рейтинг (0-10)")]
    public double Rating { get; set; }

    [DataType(DataType.Date)]
    [Display(Name = "Дата на премиера")]
    public DateTime ReleaseDate { get; set; } = DateTime.Today;

    [Display(Name = "В програмата")]
    public bool IsActive { get; set; } = true;

    public List<Screening> Screenings { get; set; } = new();
}
