using System.ComponentModel.DataAnnotations;

namespace GymManagementRazor.Enums;

public enum SubscriptionStatus
{
    [Display(Name = "فعال")]
    Active = 1,

    [Display(Name = "در انتظار شروع")]
    Pending = 2,

    [Display(Name = "منقضی‌شده")]
    Expired = 3,

    [Display(Name = "لغوشده")]
    Cancelled = 4
}
