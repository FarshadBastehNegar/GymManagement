using GymManagementRazor.Data;
using GymManagementRazor.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace GymManagementRazor.Pages.Members;

public class DeleteModel : PageModel
{
    private readonly ApplicationDbContext _context;

    public DeleteModel(ApplicationDbContext context)
    {
        _context = context;
    }

    [BindProperty]
    public Member Member { get; set; } = new();

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var member = await _context.Members.FirstOrDefaultAsync(x => x.Id == id);
        if (member is null)
        {
            return NotFound();
        }

        Member = member;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id)
    {
        var member = await _context.Members.FindAsync(id);
        if (member is null)
        {
            return NotFound();
        }

        var hasRecords = await _context.Subscriptions.AnyAsync(x => x.MemberId == id) ||
                         await _context.Payments.AnyAsync(x => x.MemberId == id);

        if (hasRecords)
        {
            member.IsActive = false;
            await _context.SaveChangesAsync();
            TempData["WarningMessage"] = "این عضو سابقه اشتراک یا پرداخت دارد؛ به جای حذف، غیرفعال شد.";
        }
        else
        {
            _context.Members.Remove(member);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "عضو با موفقیت حذف شد.";
        }

        return RedirectToPage("Index");
    }
}
