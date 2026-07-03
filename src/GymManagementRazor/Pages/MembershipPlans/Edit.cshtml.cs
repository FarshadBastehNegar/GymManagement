using GymManagementRazor.Data;
using GymManagementRazor.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace GymManagementRazor.Pages.MembershipPlans;

public class EditModel : PageModel
{
    private readonly ApplicationDbContext _context;

    public EditModel(ApplicationDbContext context)
    {
        _context = context;
    }

    [BindProperty]
    public MembershipPlan MembershipPlan { get; set; } = new();

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var plan = await _context.MembershipPlans.FindAsync(id);
        if (plan is null)
        {
            return NotFound();
        }

        MembershipPlan = plan;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        _context.Attach(MembershipPlan).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!await _context.MembershipPlans.AnyAsync(x => x.Id == MembershipPlan.Id))
            {
                return NotFound();
            }
            throw;
        }

        TempData["SuccessMessage"] = "پلن عضویت با موفقیت ویرایش شد.";
        return RedirectToPage("Index");
    }
}
