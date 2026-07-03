using System.ComponentModel.DataAnnotations;

namespace GymManagementRazor.Models;

public class Member
{
    public int Id { get; set; }

    [Required(ErrorMessage = "نام الزامی است.")]
    [StringLength(50, ErrorMessage = "نام نمی‌تواند بیشتر از ۵۰ کاراکتر باشد.")]
    [Display(Name = "نام")]
    public string FirstName { get; set; } = string.Empty;

    [Required(ErrorMessage = "نام خانوادگی الزامی است.")]
    [StringLength(50, ErrorMessage = "نام خانوادگی نمی‌تواند بیشتر از ۵۰ کاراکتر باشد.")]
    [Display(Name = "نام خانوادگی")]
    public string LastName { get; set; } = string.Empty;

    [Required(ErrorMessage = "شماره موبایل الزامی است.")]
    [Phone(ErrorMessage = "فرمت شماره موبایل معتبر نیست.")]
    [StringLength(20)]
    [Display(Name = "شماره موبایل")]
    public string Mobile { get; set; } = string.Empty;

    [StringLength(20)]
    [Display(Name = "کد ملی")]
    public string? NationalCode { get; set; }

    [Required]
    [DataType(DataType.Date)]
    [Display(Name = "تاریخ عضویت")]
    public DateTime JoinDate { get; set; } = DateTime.Today;

    [Display(Name = "فعال است؟")]
    public bool IsActive { get; set; } = true;

    public ICollection<Subscription> Subscriptions { get; set; } = new List<Subscription>();
    public ICollection<Payment> Payments { get; set; } = new List<Payment>();

    [Display(Name = "نام کامل")]
    public string FullName => $"{FirstName} {LastName}";
}
