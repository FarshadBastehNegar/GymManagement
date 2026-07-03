using GymManagementRazor.Data;
using GymManagementRazor.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace GymManagementRazor.Pages.Members;

public class CreateModel : PageModel
{
    private readonly ApplicationDbContext _context;

    public CreateModel(ApplicationDbContext context)
    {
        _context = context;
    }

    [BindProperty]
    public Member Member { get; set; } = new();

    public void OnGet()
    {
        Member.JoinDate = DateTime.Today;
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        _context.Members.Add(Member);
        await _context.SaveChangesAsync();
        TempData["SuccessMessage"] = "عضو جدید با موفقیت ثبت شد.";
        return RedirectToPage("Index");
    }
}
