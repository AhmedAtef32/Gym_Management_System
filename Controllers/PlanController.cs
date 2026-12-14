using GYM_Project.Contexts;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GYM_Project.Controllers
{
    public class PlanController : Controller
    {
        private readonly GymDbContext _dbcontext = new();
        public async Task<IActionResult> Index()
        {
            var plans = await _dbcontext.plans.AsNoTracking().ToListAsync();

            return View(plans);
        }
    }
}
