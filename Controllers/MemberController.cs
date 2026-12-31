using GYM_Project.IServices;
using GYM_Project.ViewModels.Member;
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

    public async Task<IActionResult> Create() =>View();

    [HttpPost]
    public async Task<IActionResult> Create(CreateMemberViewModel createMemberViewModel, CancellationToken ct)
    {
        if (!ModelState.IsValid)
            return View(createMemberViewModel);
            
        

        bool result = await _memberServices.CreateAsync(createMemberViewModel, ct);

        if (result)
        {
            TempData["SuccessMassage"] = "Member Created Successfuly";
            return RedirectToAction(nameof(Index));
        }
        else
        {
            return View(createMemberViewModel);

        }
    }

    public async Task<IActionResult> Edit( [FromRoute]int id, CancellationToken ct)
    {
        var EditMemberViewModel = await _memberServices.GetMemberForEditAsync(id, ct);
        return  View(EditMemberViewModel);
    }
}
