using GymManagementRazor.Data;
using GymManagementRazor.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace GymManagementRazor.Pages.Payments;

public class EditModel : PageModel
{
    private readonly ApplicationDbContext _context;

    public EditModel(ApplicationDbContext context)
    {
        _context = context;
    }

    [BindProperty]
    public Payment Payment { get; set; } = new();

    public SelectList MemberOptions { get; set; } = default!;
    public List<SelectListItem> SubscriptionOptions { get; set; } = new();

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var payment = await _context.Payments.FindAsync(id);
        if (payment is null)
        {
            return NotFound();
        }

        Payment = payment;
        await LoadSelectListsAsync();
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            await LoadSelectListsAsync();
            return Page();
        }

        _context.Attach(Payment).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!await _context.Payments.AnyAsync(x => x.Id == Payment.Id))
            {
                return NotFound();
            }
            throw;
        }

        TempData["SuccessMessage"] = "پرداخت با موفقیت ویرایش شد.";
        return RedirectToPage("Index");
    }

    private async Task LoadSelectListsAsync()
    {
        var membersQuery = _context.Members
            .OrderBy(x => x.LastName)
            .ThenBy(x => x.FirstName)
            .AsQueryable();

        var members = await membersQuery.ToListAsync();

        MemberOptions = new SelectList(
            members.Select(x => new { x.Id, Name = $"{x.FullName} - {x.Mobile}" }),
            "Id",
            "Name");

        var subscriptions = await _context.Subscriptions
            .Include(x => x.Member)
            .Include(x => x.MembershipPlan)
            .OrderByDescending(x => x.StartDate)
            .ToListAsync();

        SubscriptionOptions = subscriptions
            .Select(x => new SelectListItem
            {
                Value = x.Id.ToString(),
                Text = $"{x.Member?.FullName} | {x.MembershipPlan?.Name} | {x.EndDate:yyyy/MM/dd}"
            })
            .ToList();

        SubscriptionOptions.Insert(0, new SelectListItem { Value = "", Text = "بدون اتصال به اشتراک" });
    }
}
