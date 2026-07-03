using GymManagementRazor.Enums;
using GymManagementRazor.Models;
using Microsoft.EntityFrameworkCore;

namespace GymManagementRazor.Data;

public static class DbInitializer
{
    public static async Task SeedAsync(ApplicationDbContext context)
    {
        if (!await context.MembershipPlans.AnyAsync())
        {
            context.MembershipPlans.AddRange(
                new MembershipPlan
                {
                    Name = "اشتراک یک‌ماهه",
                    DurationInDays = 30,
                    Price = 1200000,
                    Description = "مناسب شروع تمرین و تست باشگاه",
                    IsActive = true
                },
                new MembershipPlan
                {
                    Name = "اشتراک سه‌ماهه",
                    DurationInDays = 90,
                    Price = 3200000,
                    Description = "پلن اقتصادی برای تمرین منظم",
                    IsActive = true
                },
                new MembershipPlan
                {
                    Name = "اشتراک شش‌ماهه",
                    DurationInDays = 180,
                    Price = 5900000,
                    Description = "مناسب اعضای ثابت باشگاه",
                    IsActive = true
                }
            );

            await context.SaveChangesAsync();
        }

        if (!await context.Members.AnyAsync())
        {
            context.Members.AddRange(
                new Member
                {
                    FirstName = "علی",
                    LastName = "محمدی",
                    Mobile = "09120000001",
                    NationalCode = "0011111111",
                    JoinDate = DateTime.Today.AddDays(-25),
                    IsActive = true
                },
                new Member
                {
                    FirstName = "سارا",
                    LastName = "احمدی",
                    Mobile = "09120000002",
                    NationalCode = "0022222222",
                    JoinDate = DateTime.Today.AddDays(-70),
                    IsActive = true
                }
            );

            await context.SaveChangesAsync();
        }

        if (!await context.Subscriptions.AnyAsync())
        {
            var firstMember = await context.Members.FirstAsync();
            var firstPlan = await context.MembershipPlans.FirstAsync();

            context.Subscriptions.Add(new Subscription
            {
                MemberId = firstMember.Id,
                MembershipPlanId = firstPlan.Id,
                StartDate = DateTime.Today.AddDays(-10),
                EndDate = DateTime.Today.AddDays(firstPlan.DurationInDays - 10),
                Status = SubscriptionStatus.Active
            });

            await context.SaveChangesAsync();
        }

        if (!await context.Payments.AnyAsync())
        {
            var subscription = await context.Subscriptions.Include(x => x.Member).FirstAsync();

            context.Payments.Add(new Payment
            {
                MemberId = subscription.MemberId,
                SubscriptionId = subscription.Id,
                Amount = 1200000,
                PaymentDate = DateTime.Today.AddDays(-10),
                Method = PaymentMethod.POS,
                TrackingCode = "POS-1001",
                Description = "پرداخت نمونه اولیه"
            });

            await context.SaveChangesAsync();
        }
    }
}
