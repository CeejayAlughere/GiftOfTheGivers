
using GiftOfTheGivers.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GiftOfTheGivers.Controllers
{
    [AllowAnonymous]
    public class UpdatesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public UpdatesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: /Updates
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var updates = await _context.OrganisationUpdates
                .AsNoTracking()
                .Include(u => u.Author)
                .Where(u => u.IsPublished)
                .OrderByDescending(u => u.PublishedAt ?? u.CreatedAt)
                .ToListAsync();

            return View(updates);
        }

        // GET: /Updates/Details/5
        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var update = await _context.OrganisationUpdates
                .AsNoTracking()
                .Include(u => u.Author)
                .FirstOrDefaultAsync(u => u.Id == id && u.IsPublished);

            if (update == null)
            {
                return NotFound();
            }

            return View(update);
        }
    }
}
