using GymManagementRazor.Data;
using GymManagementRazor.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace GymManagementRazor.Pages.MembershipPlans;

[Authorize]
public class IndexModel : PageModel
{
    private readonly ApplicationDbContext _context;

    public IndexModel(ApplicationDbContext context)
    {
        _context = context;
    }

    public IList<MembershipPlan> MembershipPlans { get; set; } = new List<MembershipPlan>();

    public async Task OnGetAsync()
    {
        MembershipPlans = await _context.MembershipPlans
            .Include(x => x.Subscriptions)
            .OrderBy(x => x.Price)
            .ToListAsync();
    }
}
