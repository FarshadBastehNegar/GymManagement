using System.ComponentModel.DataAnnotations;

namespace GymManagementRazor.Models.ViewModels;

public class LoginRequestViewModel
{
    [Required]
    [Display(Name = "نام کاربری")]
    public string UserName { get; set; }

    [Required]
    [DataType(DataType.Password)]
    [Display(Name = "گذرواژه")]
    public string Password { get; set; }

    [Display(Name = "مرا به خاطر بسپار")]
    public bool RememberMe { get; set; }
}
