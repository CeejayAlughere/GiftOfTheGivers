
using System.Security.Claims;
using GiftOfTheGivers.Data;
using GiftOfTheGivers.Models;
using GiftOfTheGivers.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GiftOfTheGivers.Controllers
{
    [Authorize(Roles = "Employee")]
    public class EmployeeUpdatesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _environment;

        private const long MaxImageSize = 5 * 1024 * 1024;

        private static readonly string[] AllowedCategories =
        {
            "News",
            "Announcements",
            "Relief Operations",
            "Fundraising",
            "Community",
            "Events"
        };

        public EmployeeUpdatesController(
            ApplicationDbContext context,
            IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }

        // GET: /EmployeeUpdates
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var updates = await _context.OrganisationUpdates
                .AsNoTracking()
                .Include(u => u.Author)
                .OrderByDescending(u => u.CreatedAt)
                .ToListAsync();

            return View(updates);
        }

        // GET: /EmployeeUpdates/Create
        [HttpGet]
        public IActionResult Create()
        {
            ViewBag.Categories = AllowedCategories;
            return View(new OrganisationUpdateViewModel());
        }

        // POST: /EmployeeUpdates/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            OrganisationUpdateViewModel model)
        {
            ViewBag.Categories = AllowedCategories;

            if (!AllowedCategories.Contains(model.Category))
            {
                ModelState.AddModelError(
                    nameof(model.Category),
                    "Please select a valid category.");
            }

            if (model.Image != null &&
                !await IsValidImageAsync(model.Image))
            {
                ModelState.AddModelError(
                    nameof(model.Image),
                    "Please upload a valid JPG, PNG or WEBP image under 5 MB.");
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var authorId = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(authorId))
            {
                return Forbid();
            }

            string? imagePath = null;

            if (model.Image != null)
            {
                imagePath = await SaveImageAsync(model.Image);
            }

            var update = new OrganisationUpdate
            {
                Title = model.Title.Trim(),
                Content = model.Content.Trim(),
                Category = model.Category,
                ImagePath = imagePath,
                AuthorId = authorId,
                CreatedAt = DateTime.UtcNow,
                IsPublished = model.IsPublished,
                PublishedAt = model.IsPublished
                    ? DateTime.UtcNow
                    : null
            };

            _context.OrganisationUpdates.Add(update);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] =
                "News update created successfully.";

            return RedirectToAction(nameof(Index));
        }

        // GET: /EmployeeUpdates/Edit/5
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var update = await _context.OrganisationUpdates
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.Id == id);

            if (update == null)
            {
                return NotFound();
            }

            ViewBag.Categories = AllowedCategories;

            var model = new OrganisationUpdateViewModel
            {
                Id = update.Id,
                Title = update.Title,
                Content = update.Content,
                Category = update.Category,
                IsPublished = update.IsPublished,
                ExistingImagePath = update.ImagePath
            };

            return View(model);
        }

        // POST: /EmployeeUpdates/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            OrganisationUpdateViewModel model)
        {
            ViewBag.Categories = AllowedCategories;

            if (id != model.Id)
            {
                return BadRequest();
            }

            if (!AllowedCategories.Contains(model.Category))
            {
                ModelState.AddModelError(
                    nameof(model.Category),
                    "Please select a valid category.");
            }

            if (model.Image != null &&
                !await IsValidImageAsync(model.Image))
            {
                ModelState.AddModelError(
                    nameof(model.Image),
                    "Please upload a valid JPG, PNG or WEBP image under 5 MB.");
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var update = await _context.OrganisationUpdates
                .FirstOrDefaultAsync(u => u.Id == id);

            if (update == null)
            {
                return NotFound();
            }

            var oldImagePath = update.ImagePath;

            update.Title = model.Title.Trim();
            update.Content = model.Content.Trim();
            update.Category = model.Category;
            update.UpdatedAt = DateTime.UtcNow;

            if (model.Image != null)
            {
                update.ImagePath = await SaveImageAsync(model.Image);
            }

            if (model.IsPublished && !update.IsPublished)
            {
                update.PublishedAt = DateTime.UtcNow;
            }

            update.IsPublished = model.IsPublished;

            await _context.SaveChangesAsync();

            if (model.Image != null && !string.IsNullOrEmpty(oldImagePath))
            {
                DeleteImage(oldImagePath);
            }

            TempData["SuccessMessage"] =
                "News update updated successfully.";

            return RedirectToAction(nameof(Index));
        }

        // POST: /EmployeeUpdates/TogglePublish/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> TogglePublish(int id)
        {
            var update = await _context.OrganisationUpdates
                .FirstOrDefaultAsync(u => u.Id == id);

            if (update == null)
            {
                return NotFound();
            }

            update.IsPublished = !update.IsPublished;

            if (update.IsPublished && update.PublishedAt == null)
            {
                update.PublishedAt = DateTime.UtcNow;
            }

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = update.IsPublished
                ? "Article published successfully."
                : "Article unpublished successfully.";

            return RedirectToAction(nameof(Index));
        }

        // GET: /EmployeeUpdates/Delete/5
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var update = await _context.OrganisationUpdates
                .AsNoTracking()
                .Include(u => u.Author)
                .FirstOrDefaultAsync(u => u.Id == id);

            if (update == null)
            {
                return NotFound();
            }

            return View(update);
        }

        // POST: /EmployeeUpdates/Delete/5
        [HttpPost]
        [ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var update = await _context.OrganisationUpdates
                .FirstOrDefaultAsync(u => u.Id == id);

            if (update == null)
            {
                return NotFound();
            }

            var imagePath = update.ImagePath;

            _context.OrganisationUpdates.Remove(update);
            await _context.SaveChangesAsync();

            if (!string.IsNullOrEmpty(imagePath))
            {
                DeleteImage(imagePath);
            }

            TempData["SuccessMessage"] =
                "News update deleted successfully.";

            return RedirectToAction(nameof(Index));
        }

        // Validate image size, extension and file signature.
        private async Task<bool> IsValidImageAsync(IFormFile image)
        {
            if (image.Length == 0 || image.Length > MaxImageSize)
            {
                return false;
            }

            var extension = Path.GetExtension(image.FileName)
                .ToLowerInvariant();

            var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".webp" };

            if (!allowedExtensions.Contains(extension))
            {
                return false;
            }

            var header = new byte[12];

            await using var stream = image.OpenReadStream();

            var bytesRead = await stream.ReadAsync(header, 0, header.Length);

            if (extension == ".jpg" || extension == ".jpeg")
            {
                return bytesRead >= 3 &&
                       header[0] == 0xFF &&
                       header[1] == 0xD8 &&
                       header[2] == 0xFF;
            }

            if (extension == ".png")
            {
                return bytesRead >= 8 &&
                       header[0] == 0x89 &&
                       header[1] == 0x50 &&
                       header[2] == 0x4E &&
                       header[3] == 0x47 &&
                       header[4] == 0x0D &&
                       header[5] == 0x0A &&
                       header[6] == 0x1A &&
                       header[7] == 0x0A;
            }

            if (extension == ".webp")
            {
                return bytesRead >= 12 &&
                       header[0] == 'R' &&
                       header[1] == 'I' &&
                       header[2] == 'F' &&
                       header[3] == 'F' &&
                       header[8] == 'W' &&
                       header[9] == 'E' &&
                       header[10] == 'B' &&
                       header[11] == 'P';
            }

            return false;
        }

        // Save image using a generated filename.
        private async Task<string> SaveImageAsync(IFormFile image)
        {
            var uploadsFolder = Path.Combine(
                _environment.WebRootPath,
                "uploads",
                "updates");

            Directory.CreateDirectory(uploadsFolder);

            var extension = Path.GetExtension(image.FileName)
                .ToLowerInvariant();

            var fileName = $"{Guid.NewGuid():N}{extension}";

            var filePath = Path.Combine(uploadsFolder, fileName);

            await using var stream = new FileStream(
                filePath,
                FileMode.CreateNew);

            await image.CopyToAsync(stream);

            return $"/uploads/updates/{fileName}";
        }

        // Delete only files belonging to the updates upload folder.
        private void DeleteImage(string imagePath)
        {
            var fileName = Path.GetFileName(imagePath);

            if (string.IsNullOrWhiteSpace(fileName))
            {
                return;
            }

            var uploadsFolder = Path.GetFullPath(
                Path.Combine(
                    _environment.WebRootPath,
                    "uploads",
                    "updates"));

            var filePath = Path.GetFullPath(
                Path.Combine(uploadsFolder, fileName));

            if (filePath.StartsWith(
                    uploadsFolder + Path.DirectorySeparatorChar,
                    StringComparison.Ordinal) &&
                System.IO.File.Exists(filePath))
            {
                System.IO.File.Delete(filePath);
            }
        }
    }
}
