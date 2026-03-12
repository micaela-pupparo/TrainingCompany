using TrainingCompany.Models;

namespace TrainingCompany.Discounts;

public sealed class VipDiscountPolicy : IDiscountPolicy
{
    public string Name => "VIP";
    public decimal Percentage { get; }

    public VipDiscountPolicy(decimal percentage)
    {
        if (percentage is <= 0m or >= 100m)
        {
            throw new ArgumentOutOfRangeException(nameof(percentage));
        }

        Percentage = percentage;
    }

    public bool IsApplicable(Customer customer, WorkshopSession session) => customer.IsVip;

    public Money Apply(Money currentPrice, Customer customer, WorkshopSession session)
    {
        return currentPrice * ((100m - Percentage) / 100m);
    }
}
