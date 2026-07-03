using GymManagementRazor.Data;
using GymManagementRazor.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace GymManagementRazor.Pages.Payments;

public class DetailsModel : PageModel
{
    private readonly ApplicationDbContext _context;

    public DetailsModel(ApplicationDbContext context)
    {
        _context = context;
    }

    public Payment Payment { get; set; } = new();

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var payment = await _context.Payments
            .Include(x => x.Member)
            .Include(x => x.Subscription)
                .ThenInclude(x => x!.MembershipPlan)
            .FirstOrDefaultAsync(x => x.Id == id);

        if (payment is null)
        {
            return NotFound();
        }

        Payment = payment;
        return Page();
    }
}
