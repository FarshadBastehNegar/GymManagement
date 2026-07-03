using GymManagementRazor.Data;
using GymManagementRazor.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace GymManagementRazor.Pages.Subscriptions;

public class DeleteModel : PageModel
{
    private readonly ApplicationDbContext _context;

    public DeleteModel(ApplicationDbContext context)
    {
        _context = context;
    }

    [BindProperty]
    public Subscription Subscription { get; set; } = new();

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var subscription = await _context.Subscriptions
            .Include(x => x.Member)
            .Include(x => x.MembershipPlan)
            .FirstOrDefaultAsync(x => x.Id == id);

        if (subscription is null)
        {
            return NotFound();
        }

        Subscription = subscription;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id)
    {
        var subscription = await _context.Subscriptions.FindAsync(id);
        if (subscription is null)
        {
            return NotFound();
        }

        _context.Subscriptions.Remove(subscription);
        await _context.SaveChangesAsync();
        TempData["SuccessMessage"] = "اشتراک با موفقیت حذف شد.";
        return RedirectToPage("Index");
    }
}
