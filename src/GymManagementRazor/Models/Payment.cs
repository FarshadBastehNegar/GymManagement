using GymManagementRazor.Enums;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GymManagementRazor.Models;

public class Payment
{
    public int Id { get; set; }

    [Required]
    [Display(Name = "عضو")]
    public int MemberId { get; set; }

    public Member? Member { get; set; }

    [Display(Name = "اشتراک")]
    public int? SubscriptionId { get; set; }

    public Subscription? Subscription { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    [Range(1, 999999999, ErrorMessage = "مبلغ پرداختی باید بیشتر از صفر باشد.")]
    [Display(Name = "مبلغ")]
    public decimal Amount { get; set; }

    [Required]
    [DataType(DataType.Date)]
    [Display(Name = "تاریخ پرداخت")]
    public DateTime PaymentDate { get; set; } = DateTime.Today;

    [Display(Name = "روش پرداخت")]
    public PaymentMethod Method { get; set; } = PaymentMethod.POS;

    [StringLength(100)]
    [Display(Name = "کد پیگیری")]
    public string? TrackingCode { get; set; }

    [StringLength(500)]
    [Display(Name = "توضیحات")]
    public string? Description { get; set; }
}
