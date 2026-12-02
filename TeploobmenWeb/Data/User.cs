using System.ComponentModel.DataAnnotations;

namespace TeploobmenWeb.Data;

public class User
{
    public int UserId { get; set; }

    [Required]
    [MaxLength(200)]
    public string Email { get; set; } = string.Empty;

    [Required]
    public string PasswordHash { get; set; } = string.Empty;

    public List<InputData> InputDatas { get; set; } = new();
}
