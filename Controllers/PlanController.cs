using GYM_Project.Contexts;
using GYM_Project.Entites;
using GYM_Project.IRepositories;
using GYM_Project.IServices;
using GYM_Project.Repositories;
using GYM_Project.ViewModels.Plan;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GYM_Project.Controllers
{
    public class PlanController : Controller
    {
        private readonly IPlanServices _planServices;
        
        public PlanController( IPlanServices _planServices)
        {
            this._planServices = _planServices;
        }
        public async Task<IActionResult> Index()
        {
            var planListViewModel = await _planServices.GetAllAsync();
            return View(planListViewModel);
        }


        public async Task<IActionResult> Edit(int id , CancellationToken cancellationToken)
        {
            var planToEdie = await _planServices.GetToUpdateAsync(id, cancellationToken);

            if (planToEdie is null )
            {
                TempData["ErrorMassage"] = "This plan is unavailable or Cannot To Edit .";
                return RedirectToAction(nameof(Index));
            }

            return View(planToEdie);
        }

        [ValidateAntiForgeryToken]
        [HttpPost]
        public async Task<IActionResult> Edit(int id, UpdatePlanViewModel UpdatedPlan,CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid)
            {
                return View(UpdatedPlan);
            }

            var result = await _planServices.UpdateAsync(id, UpdatedPlan, cancellationToken);

            if (result > 0)
            {
                TempData["SuccessMassage"] = "Plan Update Successfuly";
                return RedirectToAction(nameof(Index));
            }
              TempData["ErrorMassage"] = "Cannot Update this Plan";
              return View(UpdatedPlan);
        }

        [ValidateAntiForgeryToken]
        [HttpPost]
        public async Task<IActionResult> ToogleActive(int id, CancellationToken cancellationToken)
        {

            var result = await _planServices.TogglePlanActivationAsync(id, cancellationToken);

            if (result)
                TempData["SuccessMessage"] = "Plan status has been updated successfully.";
            else
                TempData["ErrorMessage"] = "Unable to update the plan status. Please try again.";


            return RedirectToAction(nameof(Index));
        }

    }
}
