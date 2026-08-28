using System.ComponentModel.DataAnnotations;

namespace GiftOfTheGivers.Models
{
public class Volunteer
{
public int Id { get; set; }

    [Required]
    [Display(Name = "Full Name")]
    public string Name { get; set; } = string.Empty;

    [Required]
    public string Skills { get; set; } = string.Empty;

    [Required]
    public string Availability { get; set; } = string.Empty;

    [EmailAddress]
    [Display(Name = "Email Address")]
    public string? Email { get; set; }

    public DateTime RegistrationDate { get; set; } = DateTime.UtcNow;
}

}
