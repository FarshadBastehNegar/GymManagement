using GymManagementRazor.Data;
using GymManagementRazor.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace GymManagementRazor.Pages.MembershipPlans;

public class CreateModel : PageModel
{
    private readonly ApplicationDbContext _context;

    public CreateModel(ApplicationDbContext context)
    {
        _context = context;
    }

    [BindProperty]
    public MembershipPlan MembershipPlan { get; set; } = new();

    public IActionResult OnGet() => Page();

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        _context.MembershipPlans.Add(MembershipPlan);
        await _context.SaveChangesAsync();
        TempData["SuccessMessage"] = "پلن عضویت با موفقیت ثبت شد.";
        return RedirectToPage("Index");
    }
}
