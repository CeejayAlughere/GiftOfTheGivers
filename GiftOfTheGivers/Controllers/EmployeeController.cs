using GiftOfTheGivers.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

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

    public IActionResult Index()
    {
        var volunteers = _context.Volunteers
            .OrderByDescending(v => v.RegistrationDate)
            .ToList();

        return View(volunteers);
    }
}

}
