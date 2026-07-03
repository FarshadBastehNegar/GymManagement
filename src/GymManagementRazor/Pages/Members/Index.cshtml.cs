using GymManagementRazor.Data;
using GymManagementRazor.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace GymManagementRazor.Pages.Members;

[Authorize]
public class IndexModel : PageModel
{
    private readonly ApplicationDbContext _context;

    public IndexModel(ApplicationDbContext context)
    {
        _context = context;
    }

    public IList<Member> Members { get; set; } = new List<Member>();

    [BindProperty(SupportsGet = true)]
    public string? Search { get; set; }

    public async Task OnGetAsync()
    {
        var query = _context.Members
            .Include(x => x.Subscriptions)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(Search))
        {
            query = query.Where(x => x.FirstName.Contains(Search) ||
                                     x.LastName.Contains(Search) ||
                                     x.Mobile.Contains(Search) ||
                                     (x.NationalCode != null && x.NationalCode.Contains(Search)));
        }

        Members = await query
            .OrderByDescending(x => x.Id)
            .ToListAsync();
    }
}
