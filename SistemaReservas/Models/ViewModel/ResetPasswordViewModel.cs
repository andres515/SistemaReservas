using System.ComponentModel.DataAnnotations;

public class ResetPasswordViewModel
{
    public string Token { get; set; }

    public string Email { get; set; }

    [Required]
    public string Password { get; set; }

    [Compare("Password")]
    public string ConfirmPassword { get; set; }
}