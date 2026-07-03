using System.ComponentModel.DataAnnotations;

namespace GymManagementRazor.Enums;

public enum PaymentMethod
{
    [Display(Name = "نقدی")]
    Cash = 1,

    [Display(Name = "کارت‌خوان")]
    POS = 2,

    [Display(Name = "کارت به کارت")]
    CardToCard = 3,

    [Display(Name = "آنلاین")]
    Online = 4
}
