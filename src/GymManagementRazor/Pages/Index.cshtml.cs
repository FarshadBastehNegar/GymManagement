using GymManagementRazor.Data;
using GymManagementRazor.Enums;
using GymManagementRazor.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace GymManagementRazor.Pages;

[Authorize]
public class IndexModel : PageModel
{
    private readonly ApplicationDbContext _context;

    public IndexModel(ApplicationDbContext context)
    {
        _context = context;
    }

    public int TotalMembers { get; set; }
    public int ActiveMembers { get; set; }
    public int ActiveSubscriptions { get; set; }
    public int ExpiredSubscriptions { get; set; }
    public decimal TotalPayments { get; set; }
    public IList<Payment> LastPayments { get; set; } = new List<Payment>();
    public IList<Subscription> ExpiringSubscriptions { get; set; } = new List<Subscription>();

    public async Task OnGetAsync()
    {
        var today = DateTime.Today;
        var nextSevenDays = today.AddDays(7);

        TotalMembers = await _context.Members.CountAsync();
        ActiveMembers = await _context.Members.CountAsync(x => x.IsActive);
        ActiveSubscriptions = await _context.Subscriptions.CountAsync(x => x.Status == SubscriptionStatus.Active && x.EndDate >= today);
        ExpiredSubscriptions = await _context.Subscriptions.CountAsync(x => x.EndDate < today || x.Status == SubscriptionStatus.Expired);
        TotalPayments = await _context.Payments.SumAsync(x => (decimal?)x.Amount) ?? 0;

        LastPayments = await _context.Payments
            .Include(x => x.Member)
            .OrderByDescending(x => x.PaymentDate)
            .ThenByDescending(x => x.Id)
            .Take(5)
            .ToListAsync();

        ExpiringSubscriptions = await _context.Subscriptions
            .Include(x => x.Member)
            .Include(x => x.MembershipPlan)
            .Where(x => x.Status == SubscriptionStatus.Active && x.EndDate >= today && x.EndDate <= nextSevenDays)
            .OrderBy(x => x.EndDate)
            .Take(5)
            .ToListAsync();
    }
}
