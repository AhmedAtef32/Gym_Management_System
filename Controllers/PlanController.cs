using GYM_Project.Contexts;
using GYM_Project.IRepositories;
using GYM_Project.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GYM_Project.Controllers
{
    public class PlanController : Controller
    {
        private readonly IPlanRepository _planRepository ;

        public PlanController(IPlanRepository _planRepository)
        {
            this._planRepository = _planRepository;
        }
        public async Task<IActionResult> Index()
        {
            var plans = await _planRepository.GetAllAsync();

            return View(plans);
        }
    }
}
