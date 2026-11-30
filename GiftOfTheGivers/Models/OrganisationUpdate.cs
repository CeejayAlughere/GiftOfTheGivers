
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace GiftOfTheGivers.Models
{
    public class OrganisationUpdate
    {
        public int Id { get; set; }

        [Required]
        [StringLength(150)]
        public string Title { get; set; } = string.Empty;

        [Required]
        public string Content { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string Category { get; set; } = string.Empty;

        // Optional uploaded photograph
        public string? ImagePath { get; set; }

        // Record creation and modification dates
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime? UpdatedAt { get; set; }

        // Only populated when an update is published
        public DateTime? PublishedAt { get; set; }

        // New updates are drafts by default
        public bool IsPublished { get; set; } = false;

        // Identity account responsible for creating the update
        [Required]
        public string AuthorId { get; set; } = string.Empty;

        public IdentityUser? Author { get; set; }
    }
}
