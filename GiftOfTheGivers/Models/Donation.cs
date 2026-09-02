using System.ComponentModel.DataAnnotations;

namespace GiftOfTheGivers.Models
{
    public class Donation
    {
        public int Id { get; set; }

        [Required]
        [Range(1, 100000000)]
        public decimal Amount { get; set; }

        [Required]
        public string Currency { get; set; } = "ZAR";

        [Required]
        public string DonationType { get; set; } = "One-time";

        public string? DonorName { get; set; }

        public string? DonorEmail { get; set; }

        public DateTime DonationDate { get; set; } = DateTime.UtcNow;

        [Required]
        public string CardholderName { get; set; } = string.Empty;

        [Required]
        [CreditCard]
        public string CardNumber { get; set; } = string.Empty;

        [Required]
        public string ExpiryDate { get; set; } = string.Empty;

        [Required]
        [StringLength(4, MinimumLength = 3)]
        public string CVV { get; set; } = string.Empty;

        public string? DonorUserId { get; set; }
    }
}