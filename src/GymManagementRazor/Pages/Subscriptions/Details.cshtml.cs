using GymManagementRazor.Data;
using GymManagementRazor.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace GymManagementRazor.Pages.Subscriptions;

public class DetailsModel : PageModel
{
    private readonly ApplicationDbContext _context;

    public DetailsModel(ApplicationDbContext context)
    {
        _context = context;
    }

    public Subscription Subscription { get; set; } = new();

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var subscription = await _context.Subscriptions
            .Include(x => x.Member)
            .Include(x => x.MembershipPlan)
            .Include(x => x.Payments)
            .FirstOrDefaultAsync(x => x.Id == id);

        if (subscription is null)
        {
            return NotFound();
        }

        Subscription = subscription;
        return Page();
    }
}
