using GymManagementRazor.Data;
using GymManagementRazor.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace GymManagementRazor.Pages.Payments;

[Authorize]
public class IndexModel : PageModel
{
    private readonly ApplicationDbContext _context;

    public IndexModel(ApplicationDbContext context)
    {
        _context = context;
    }

    public IList<Payment> Payments { get; set; } = new List<Payment>();

    [BindProperty(SupportsGet = true)]
    public string? Search { get; set; }

    public async Task OnGetAsync()
    {
        var query = _context.Payments
            .Include(x => x.Member)
            .Include(x => x.Subscription)
                .ThenInclude(x => x!.MembershipPlan)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(Search))
        {
            query = query.Where(x =>
                (x.Member != null && (x.Member.FirstName.Contains(Search) || x.Member.LastName.Contains(Search) || x.Member.Mobile.Contains(Search))) ||
                (x.TrackingCode != null && x.TrackingCode.Contains(Search)));
        }

        Payments = await query
            .OrderByDescending(x => x.PaymentDate)
            .ThenByDescending(x => x.Id)
            .ToListAsync();
    }
}
