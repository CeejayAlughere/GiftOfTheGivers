
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace GiftOfTheGivers.ViewModels
{
    public class OrganisationUpdateViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Please enter an article title.")]
        [StringLength(150, ErrorMessage = "The title cannot exceed 150 characters.")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please enter the article content.")]
        public string Content { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please select a category.")]
        [StringLength(50)]
        public string Category { get; set; } = string.Empty;

        public IFormFile? Image { get; set; }

        public bool IsPublished { get; set; }

        public string? ExistingImagePath { get; set; }
    }
}
