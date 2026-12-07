using System.ComponentModel.DataAnnotations;

namespace CinemaManager.Models;

public class Screening
{
    public int Id { get; set; }

    [Display(Name = "Филм")]
    public int MovieId { get; set; }
    public Movie? Movie { get; set; }

    [Display(Name = "Зала")]
    public int HallId { get; set; }
    public Hall? Hall { get; set; }

    [DataType(DataType.DateTime)]
    [Display(Name = "Начало")]
    public DateTime StartTime { get; set; } = DateTime.Today.AddHours(18);

    [Range(1, 200)]
    [Display(Name = "Цена на билет (лв.)")]
    public double TicketPrice { get; set; } = 12;

    [Required, StringLength(30)]
    [Display(Name = "Език")]
    public string Language { get; set; } = "Български";

    [Display(Name = "Със субтитри")]
    public bool HasSubtitles { get; set; }

    [Range(0, 1000)]
    [Display(Name = "Свободни места")]
    public int AvailableSeats { get; set; }
}
