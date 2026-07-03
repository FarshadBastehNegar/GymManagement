using GymManagementRazor.Data;
using GymManagementRazor.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace GymManagementRazor.Pages.Payments;

public class DeleteModel : PageModel
{
    private readonly ApplicationDbContext _context;

    public DeleteModel(ApplicationDbContext context)
    {
        _context = context;
    }

    [BindProperty]
    public Payment Payment { get; set; } = new();

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var payment = await _context.Payments
            .Include(x => x.Member)
            .FirstOrDefaultAsync(x => x.Id == id);

        if (payment is null)
        {
            return NotFound();
        }

        Payment = payment;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id)
    {
        var payment = await _context.Payments.FindAsync(id);
        if (payment is null)
        {
            return NotFound();
        }

        _context.Payments.Remove(payment);
        await _context.SaveChangesAsync();
        TempData["SuccessMessage"] = "پرداخت با موفقیت حذف شد.";
        return RedirectToPage("Index");
    }
}
