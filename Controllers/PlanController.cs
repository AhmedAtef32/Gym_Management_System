using GYM_Project.Contexts;
using GYM_Project.Entites;
using GYM_Project.IRepositories;
using GYM_Project.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GYM_Project.Controllers
{
    public class PlanController : Controller
    {
        private readonly IPlanRepository _planRepository ;
        private readonly IMembershipRepository _mebershipRepository;

        public PlanController(IPlanRepository _planRepository, IMembershipRepository _mebershipRepository)
        {
            this._planRepository = _planRepository;
            this._mebershipRepository = _mebershipRepository;
        }
        public async Task<IActionResult> Index()
        {
            var plans = await _planRepository.GetAllAsync();

            return View(plans);
        }


        public async Task<IActionResult> Edit(int id , CancellationToken cancellationToken)
        {
            var plan = await _planRepository.GetByIdAsync(id, cancellationToken);

            if (plan is null || !plan.IsActive)
            {
                TempData["ErrorMassage"] = "This plan is unavailable or does not exist.";

                return RedirectToAction(nameof(Index));
            }

            var hasMemebership = await _mebershipRepository.AnyAsync(m => m.PlanId == id && m.EndDate > DateTime.Now);

            if (hasMemebership)
            {
                TempData["ErrorMassage"] = "This plan cannot be edited because it currently has active memberships. Please wait until all memberships have expired before making changes.";

                return RedirectToAction(nameof(Index));
            }


            return View(plan);

        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id, Plan UpdatedPlan,CancellationToken cancellationToken)
        {

            if (!ModelState.IsValid)
            {
                return View(UpdatedPlan);
            }

            var plan = await _planRepository.GetByIdAsync(id, cancellationToken);

            if (plan is null || !plan.IsActive)
            {
                TempData["ErrorMassage"] = "This plan is unavailable or does not exist.";

                return RedirectToAction(nameof(Index));
            }

            var hasMemebership = await _mebershipRepository.AnyAsync(m => m.PlanId == id && m.EndDate > DateTime.Now);

            if (hasMemebership)
            {
                TempData["ErrorMassage"] = "This plan cannot be edited because it currently has active memberships. Please wait until all memberships have expired before making changes.";

                return RedirectToAction(nameof(Index));
            }

            plan.Price = UpdatedPlan.Price;
            plan.DurationDays = UpdatedPlan.DurationDays;
            plan.Desctiption = UpdatedPlan.Desctiption;
            plan.UpdatedAt = DateTime.Now;


            int result = await _planRepository.UpdateAsync(cancellationToken);

            if (result > 0)
            {
                TempData["SuccessMassage"] = "Plan Update Successfuly";
                return RedirectToAction(nameof(Index));
            }
            else
            {
                return View(UpdatedPlan);
            }

        }

    }
}
