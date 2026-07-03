using GymManagementRazor.Models;
using GymManagementRazor.Models.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;

namespace GymManagementRazor.Pages.Authentication;
public class LoginModel : PageModel
{
    private readonly SignInManager<ApplicationUser> _signInManager;

    public LoginModel(SignInManager<ApplicationUser> signInManager)
    {
        _signInManager = signInManager;
    }

    [BindProperty]
    public LoginRequestViewModel Input { get; set; }

    public IActionResult OnGet() 
        => User.Identity.IsAuthenticated ? RedirectToPage("/Index") : Page();
    public async Task<IActionResult> OnPostAsync()
    {
        if (User.Identity.IsAuthenticated)
            return RedirectToPage("/Index");

        if (!ModelState.IsValid)
            return Page();

        var result = await _signInManager.PasswordSignInAsync(
            Input.UserName,
            Input.Password,
            Input.RememberMe,
            lockoutOnFailure: false);
        if (result.Succeeded)
        {
            TempData["SuccessMessage"] = "لاگین با موفقیت انجام شد";
            return RedirectToPage("/Index");
        }

        ModelState.AddModelError("", "نام کاربری یا رمز عبور اشتباه است.");

        return Page();
    }
}