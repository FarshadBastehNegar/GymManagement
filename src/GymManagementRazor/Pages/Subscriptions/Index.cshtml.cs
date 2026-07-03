using GymManagementRazor.Data;
using GymManagementRazor.Enums;
using GymManagementRazor.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace GymManagementRazor.Pages.Subscriptions;

[Authorize]
public class IndexModel : PageModel
{
    private readonly ApplicationDbContext _context;

    public IndexModel(ApplicationDbContext context)
    {
        _context = context;
    }

    public IList<Subscription> Subscriptions { get; set; } = new List<Subscription>();

    [BindProperty(SupportsGet = true)]
    public SubscriptionStatus? Status { get; set; }

    public async Task OnGetAsync()
    {
        var query = _context.Subscriptions
            .Include(x => x.Member)
            .Include(x => x.MembershipPlan)
            .AsQueryable();

        if (Status.HasValue)
        {
            query = query.Where(x => x.Status == Status.Value);
        }

        Subscriptions = await query
            .OrderByDescending(x => x.StartDate)
            .ThenByDescending(x => x.Id)
            .ToListAsync();
    }
}
