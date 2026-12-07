using System.ComponentModel.DataAnnotations;

namespace CinemaManager.Models;

public class Hall
{
    public int Id { get; set; }

    [Required, StringLength(50)]
    [Display(Name = "Име")]
    public string Name { get; set; } = "";

    [Range(1, 1000)]
    [Display(Name = "Капацитет")]
    public int Capacity { get; set; } = 100;

    [Range(0, 10)]
    [Display(Name = "Етаж")]
    public int Floor { get; set; }

    [Display(Name = "3D")]
    public bool Has3D { get; set; }

    [Range(0, 100)]
    [Display(Name = "Доплащане на билет (лв.)")]
    public double ExtraFee { get; set; }

    [StringLength(300)]
    [Display(Name = "Описание")]
    public string? Description { get; set; }

    public List<Screening> Screenings { get; set; } = new();
}
