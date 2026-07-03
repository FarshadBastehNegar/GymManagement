using GymManagementRazor.Enums;
using System.ComponentModel.DataAnnotations;

namespace GymManagementRazor.Models;

public class Subscription
{
    public int Id { get; set; }

    [Required]
    [Display(Name = "عضو")]
    public int MemberId { get; set; }

    public Member? Member { get; set; }

    [Required]
    [Display(Name = "پلن عضویت")]
    public int MembershipPlanId { get; set; }

    public MembershipPlan? MembershipPlan { get; set; }

    [Required]
    [DataType(DataType.Date)]
    [Display(Name = "تاریخ شروع")]
    public DateTime StartDate { get; set; } = DateTime.Today;

    [Required]
    [DataType(DataType.Date)]
    [Display(Name = "تاریخ پایان")]
    public DateTime EndDate { get; set; } = DateTime.Today.AddMonths(1);

    [Display(Name = "وضعیت")]
    public SubscriptionStatus Status { get; set; } = SubscriptionStatus.Active;

    public ICollection<Payment> Payments { get; set; } = new List<Payment>();
}
