using GymManagementRazor.Enums;
using System.ComponentModel.DataAnnotations;
using System.Reflection;

namespace GymManagementRazor.Helpers;

public static class UiHelper
{
    public static string GetDisplayName(Enum value)
    {
        var member = value.GetType().GetMember(value.ToString()).FirstOrDefault();
        var display = member?.GetCustomAttribute<DisplayAttribute>();
        return display?.Name ?? value.ToString();
    }

    public static string SubscriptionStatusBadgeClass(SubscriptionStatus status, DateTime endDate)
    {
        if (status == SubscriptionStatus.Active && endDate.Date < DateTime.Today)
        {
            return "bg-danger";
        }

        return status switch
        {
            SubscriptionStatus.Active => "bg-success",
            SubscriptionStatus.Pending => "bg-warning text-dark",
            SubscriptionStatus.Expired => "bg-danger",
            SubscriptionStatus.Cancelled => "bg-secondary",
            _ => "bg-secondary"
        };
    }

    public static string SubscriptionStatusText(SubscriptionStatus status, DateTime endDate)
    {
        if (status == SubscriptionStatus.Active && endDate.Date < DateTime.Today)
        {
            return "منقضی‌شده";
        }

        return GetDisplayName(status);
    }
}
