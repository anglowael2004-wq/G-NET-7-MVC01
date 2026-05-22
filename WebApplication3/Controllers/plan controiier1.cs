using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication3.DbContexts;

namespace WebApplication3.Controllers
{
    public class plan_controiier1 : Controller
    {
        //private readonly GymDbContext context;

        private readonly IPlanRepository planRepository= new planrepositer();
        public plan_controiier1(IPlanRepository planRepository)
        {
            this.planRepository = planRepository;
        }
        //public plan_controiier1()
        //{
        //    context = new GymDbContext();

        //}
        public async Task<IActionResult> Index(CancellationToken ct = default)
        {
            var plans = await planRepository.getallasync(ct:ct);
            return View(plans);
        }

        public async Task<IActionResult> Details(int id, CancellationToken ct = default)
        {
            var plan = await planRepository.getbyidasync(id, ct);
            if (plan is null)
                return RedirectToAction(nameof(Index));
            return View(plan);
        }

       
    }
}
