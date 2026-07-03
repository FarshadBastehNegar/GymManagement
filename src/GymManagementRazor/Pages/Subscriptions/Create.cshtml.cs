using GymManagementRazor.Data;
using GymManagementRazor.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace GymManagementRazor.Pages.Subscriptions;

public class CreateModel : PageModel
{
    private readonly ApplicationDbContext _context;

    public CreateModel(ApplicationDbContext context)
    {
        _context = context;
    }

    [BindProperty]
    public Subscription Subscription { get; set; } = new();

    public SelectList MemberOptions { get; set; } = default!;
    public SelectList PlanOptions { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync()
    {
        Subscription.StartDate = DateTime.Today;
        Subscription.EndDate = DateTime.Today.AddMonths(1);
        await LoadSelectListsAsync();
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (Subscription.EndDate < Subscription.StartDate)
        {
            ModelState.AddModelError("Subscription.EndDate", "تاریخ پایان نباید قبل از تاریخ شروع باشد.");
        }

        if (!ModelState.IsValid)
        {
            await LoadSelectListsAsync();
            return Page();
        }

        _context.Subscriptions.Add(Subscription);
        await _context.SaveChangesAsync();
        TempData["SuccessMessage"] = "اشتراک با موفقیت ثبت شد.";
        return RedirectToPage("Index");
    }

    private async Task LoadSelectListsAsync()
    {
        var members = await _context.Members
            .Where(x => x.IsActive)
            .OrderBy(x => x.LastName)
            .ThenBy(x => x.FirstName)
            .ToListAsync();

        var plans = await _context.MembershipPlans
            .Where(x => x.IsActive)
            .OrderBy(x => x.Price)
            .ToListAsync();

        MemberOptions = new SelectList(
            members.Select(x => new { x.Id, Name = $"{x.FullName} - {x.Mobile}" }),
            "Id",
            "Name");

        PlanOptions = new SelectList(
            plans.Select(x => new { x.Id, Name = $"{x.Name} - {x.DurationInDays} روز" }),
            "Id",
            "Name");
    }
}
