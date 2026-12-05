using System.ComponentModel.DataAnnotations;

namespace TeploobmenWeb.Models;

public class LoginViewModel
{
    [Required(ErrorMessage = "Заполните e-mail")]
    [EmailAddress(ErrorMessage = "Некорректный e-mail")]
    [Display(Name = "E-mail")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Заполните пароль")]
    [DataType(DataType.Password)]
    [Display(Name = "Пароль")]
    public string Password { get; set; } = string.Empty;
}
