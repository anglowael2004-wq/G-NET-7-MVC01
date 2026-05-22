using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication3.DbContexts;

namespace WebApplication3.Controllers
{
    public class plan_controiier1 : Controller
    {
        private readonly GymDbContext context;
        public plan_controiier1()
        {
            context = new GymDbContext();

        }
        public async Task<IActionResult> Index()
        {
            var plans = await context.Plans.ToListAsync();
            return View(plans);
        }

        public async Task<IActionResult> Details(int id)
        {
            var plan = await context.Plans.FindAsync(id);
            if (plan is null)
                return RedirectToAction(nameof(Index));
            return View(plan);
        }
    }
}
