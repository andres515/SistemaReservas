using System.ComponentModel.DataAnnotations;

public class RecuperarPasswordViewModel
{
    [Required]
    [EmailAddress]
    public string Email { get; set; }
}