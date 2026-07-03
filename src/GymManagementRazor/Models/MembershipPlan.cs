using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GymManagementRazor.Models;

public class MembershipPlan
{
    public int Id { get; set; }

    [Required(ErrorMessage = "نام پلن الزامی است.")]
    [StringLength(100)]
    [Display(Name = "نام پلن")]
    public string Name { get; set; } = string.Empty;

    [Range(1, 3650, ErrorMessage = "مدت پلن باید بیشتر از صفر باشد.")]
    [Display(Name = "مدت به روز")]
    public int DurationInDays { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    [Range(0, 999999999, ErrorMessage = "قیمت معتبر نیست.")]
    [Display(Name = "قیمت")]
    public decimal Price { get; set; }

    [StringLength(500)]
    [Display(Name = "توضیحات")]
    public string? Description { get; set; }

    [Display(Name = "فعال است؟")]
    public bool IsActive { get; set; } = true;

    public ICollection<Subscription> Subscriptions { get; set; } = new List<Subscription>();
}
