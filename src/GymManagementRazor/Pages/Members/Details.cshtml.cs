using GymManagementRazor.Data;
using GymManagementRazor.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace GymManagementRazor.Pages.Members;

public class DetailsModel : PageModel
{
    private readonly ApplicationDbContext _context;

    public DetailsModel(ApplicationDbContext context)
    {
        _context = context;
    }

    public Member Member { get; set; } = new();

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var member = await _context.Members
            .Include(x => x.Subscriptions)
                .ThenInclude(x => x.MembershipPlan)
            .Include(x => x.Payments)
            .FirstOrDefaultAsync(x => x.Id == id);

        if (member is null)
        {
            return NotFound();
        }

        Member = member;
        return Page();
    }
}
