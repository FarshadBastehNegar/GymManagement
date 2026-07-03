using GymManagementRazor.Data;
using GymManagementRazor.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace GymManagementRazor.Pages.MembershipPlans;

public class DeleteModel : PageModel
{
    private readonly ApplicationDbContext _context;

    public DeleteModel(ApplicationDbContext context)
    {
        _context = context;
    }

    [BindProperty]
    public MembershipPlan MembershipPlan { get; set; } = new();

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var plan = await _context.MembershipPlans.FirstOrDefaultAsync(x => x.Id == id);
        if (plan is null)
        {
            return NotFound();
        }

        MembershipPlan = plan;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id)
    {
        var plan = await _context.MembershipPlans.FindAsync(id);
        if (plan is null)
        {
            return NotFound();
        }

        var hasSubscriptions = await _context.Subscriptions.AnyAsync(x => x.MembershipPlanId == id);
        if (hasSubscriptions)
        {
            plan.IsActive = false;
            await _context.SaveChangesAsync();
            TempData["WarningMessage"] = "این پلن سابقه اشتراک دارد؛ به جای حذف، غیرفعال شد.";
        }
        else
        {
            _context.MembershipPlans.Remove(plan);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "پلن با موفقیت حذف شد.";
        }

        return RedirectToPage("Index");
    }
}
