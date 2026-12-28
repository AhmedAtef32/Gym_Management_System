using GYM_Project.IServices;
using Microsoft.AspNetCore.Mvc;

namespace GYM_Project.Controllers;

public class MemberController:Controller
{
    private readonly IMemberServices _memberServices;

    public MemberController(IMemberServices memberServices)
    {
        _memberServices = memberServices;
    }

    public async Task<IActionResult> Index(CancellationToken ct =default)
    {
        var members = await _memberServices.GetAllAsync(ct);

        return View(members);
    }

    public async Task<IActionResult> Details(int id,CancellationToken ct = default)
    {
        var members = await _memberServices.GetMemberDetailsWithPlan(id, ct);

        if (members is null)
        {
            TempData["ErrorMassage"] = "Cannot Find Member";
            RedirectToAction(nameof(Index));
        }

        return View(members);
    }
}
