
using GiftOfTheGivers.Data;
using GiftOfTheGivers.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GiftOfTheGivers.Controllers
{
    [Authorize(Roles = "Employee")]
    public class EmployeeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public EmployeeController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: /Employee
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var volunteers = await _context.Volunteers
                .AsNoTracking()
                .OrderByDescending(v => v.RegistrationDate)
                .ToListAsync();

            return View(volunteers);
        }

        // GET: /Employee/Edit/5
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var volunteer = await _context.Volunteers.FindAsync(id);

            if (volunteer == null)
            {
                return NotFound();
            }

            return View(volunteer);
        }

        // POST: /Employee/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            [Bind("Name,Email,Skills,Availability")] Volunteer volunteer)
        {
            if (!ModelState.IsValid)
            {
                return View(volunteer);
            }

            var existingVolunteer =
                await _context.Volunteers.FindAsync(id);

            if (existingVolunteer == null)
            {
                return NotFound();
            }

            existingVolunteer.Name = volunteer.Name;
            existingVolunteer.Email = volunteer.Email;
            existingVolunteer.Skills = volunteer.Skills;
            existingVolunteer.Availability = volunteer.Availability;

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] =
                "Volunteer details updated successfully.";

            return RedirectToAction(nameof(Index));
        }

        // GET: /Employee/Delete/5
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var volunteer = await _context.Volunteers
                .AsNoTracking()
                .FirstOrDefaultAsync(v => v.Id == id);

            if (volunteer == null)
            {
                return NotFound();
            }

            return View(volunteer);
        }

        // POST: /Employee/Delete/5
        [HttpPost]
        [ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var volunteer = await _context.Volunteers.FindAsync(id);

            if (volunteer == null)
            {
                return NotFound();
            }

            _context.Volunteers.Remove(volunteer);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] =
                "Volunteer registration deleted successfully.";

            return RedirectToAction(nameof(Index));
        }
    }
}
