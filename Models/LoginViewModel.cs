using System.ComponentModel.DataAnnotations;

namespace asp_net_mvc_authentication.Models;

public sealed class LoginViewModel
{
    [Required]
    public string UsernameOrEmail { get; set; } = string.Empty;

    [Required]
    public string Password { get; set; } = string.Empty;
}
