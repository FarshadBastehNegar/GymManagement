using GymManagementRazor.Data;
using GymManagementRazor.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace GymManagementRazor.Pages.MembershipPlans;

public class DetailsModel : PageModel
{
    private readonly ApplicationDbContext _context;

    public DetailsModel(ApplicationDbContext context)
    {
        _context = context;
    }

    public MembershipPlan MembershipPlan { get; set; } = new();

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var plan = await _context.MembershipPlans
            .Include(x => x.Subscriptions)
                .ThenInclude(x => x.Member)
            .FirstOrDefaultAsync(x => x.Id == id);

        if (plan is null)
        {
            return NotFound();
        }

        MembershipPlan = plan;
        return Page();
    }
}
