using System.ComponentModel.DataAnnotations;

namespace GymManagementRazor.Models.ViewModels;

public class RegisterRequsetViewModel
{
    [Required]
    [Display(Name = "نام کاربری")]
    public string UserName { get; set; }

    [Required]
    [Display(Name = "نام")]
    public string FirstName { get; set; }

    [Required]
    [Display(Name = "نام خانوادگی")]
    public string LastName { get; set; }

    [Required]
    [EmailAddress]
    [Display(Name = "ایمیل")]
    public string Email { get; set; }

    [Required]
    [DataType(DataType.Password)]
    [Display(Name = "گذرواژه")]
    public string Password { get; set; }

    [Required]
    [Compare(nameof(Password))]
    [DataType(DataType.Password)]
    [Display(Name = "تکرار گذرواژه")]
    public string ConfirmPassword { get; set; }
}
