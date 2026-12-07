using System.ComponentModel.DataAnnotations;

namespace CinemaManager.Models;

public class LoginViewModel
{
    [Required, EmailAddress, StringLength(100)]
    [Display(Name = "Имейл")]
    public string Email { get; set; } = "";

    [Required, DataType(DataType.Password), StringLength(100)]
    [Display(Name = "Парола")]
    public string Password { get; set; } = "";

    [Display(Name = "Запомни ме")]
    public bool RememberMe { get; set; }
}

public class RegisterViewModel
{
    [Required, EmailAddress, StringLength(100)]
    [Display(Name = "Имейл")]
    public string Email { get; set; } = "";

    [Required, DataType(DataType.Password), StringLength(100, MinimumLength = 6)]
    [Display(Name = "Парола")]
    public string Password { get; set; } = "";

    [DataType(DataType.Password), Compare(nameof(Password), ErrorMessage = "Паролите не съвпадат.")]
    [Display(Name = "Потвърди паролата")]
    public string ConfirmPassword { get; set; } = "";
}

public class UserRow
{
    public string Id { get; set; } = "";
    public string Email { get; set; } = "";
    public string Role { get; set; } = "";
}
