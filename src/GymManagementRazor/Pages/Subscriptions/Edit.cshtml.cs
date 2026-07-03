using GymManagementRazor.Data;
using GymManagementRazor.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace GymManagementRazor.Pages.Subscriptions;

public class EditModel : PageModel
{
    private readonly ApplicationDbContext _context;

    public EditModel(ApplicationDbContext context)
    {
        _context = context;
    }

    [BindProperty]
    public Subscription Subscription { get; set; } = new();

    public SelectList MemberOptions { get; set; } = default!;
    public SelectList PlanOptions { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var subscription = await _context.Subscriptions.FindAsync(id);
        if (subscription is null)
        {
            return NotFound();
        }

        Subscription = subscription;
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

        _context.Attach(Subscription).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!await _context.Subscriptions.AnyAsync(x => x.Id == Subscription.Id))
            {
                return NotFound();
            }
            throw;
        }

        TempData["SuccessMessage"] = "اشتراک با موفقیت ویرایش شد.";
        return RedirectToPage("Index");
    }

    private async Task LoadSelectListsAsync()
    {
        var members = await _context.Members
            .OrderBy(x => x.LastName)
            .ThenBy(x => x.FirstName)
            .ToListAsync();

        var plans = await _context.MembershipPlans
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
