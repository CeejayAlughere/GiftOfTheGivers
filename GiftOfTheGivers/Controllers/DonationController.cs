using GiftOfTheGivers.Data;
using GiftOfTheGivers.Models;
using GiftOfTheGivers.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace GiftOfTheGivers.Controllers
{
    [Authorize(Roles = "Donor")]
    public class DonationController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly TaxCertificateService _taxCertificateService;

        public DonationController(
            ApplicationDbContext context,
            TaxCertificateService taxCertificateService)
        {
            _context = context;
            _taxCertificateService = taxCertificateService;
        }

        // GET: /Donation
        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        // POST: /Donation
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(Donation donation)
        {
            if (!ModelState.IsValid)
            {
                return View(donation);
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized();
            }

            donation.DonorUserId = userId;
            donation.DonationDate = DateTime.UtcNow;

            _context.Donations.Add(donation);

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Success), new { id = donation.Id });
        }

        // GET: /Donation/Success/5
        [HttpGet]
        public async Task<IActionResult> Success(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized();
            }

            var donation = await _context.Donations
                .FirstOrDefaultAsync(d => d.Id == id && d.DonorUserId == userId);

            if (donation == null)
            {
                return NotFound();
            }

            return View(donation);
        }

        // GET: /Donation/History
        [HttpGet]
        public async Task<IActionResult> History()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized();
            }

            var donations = await _context.Donations
                .Where(d => d.DonorUserId == userId)
                .OrderByDescending(d => d.DonationDate)
                .ToListAsync();

            return View(donations);
        }

        // GET: /Donation/TaxCertificate/5
        [HttpGet]
        public async Task<IActionResult> TaxCertificate(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized();
            }

            var donation = await _context.Donations
                .FirstOrDefaultAsync(d => d.Id == id && d.DonorUserId == userId);

            if (donation == null)
            {
                return NotFound();
            }

            var pdf = _taxCertificateService.GenerateCertificate(donation);

            return File(
                pdf,
                "application/pdf",
                $"Donation-Tax-Certificate-{donation.Id}.pdf"
            );
        }
    }
}