using TrainingCompany.Models;

namespace TrainingCompany.Discounts;

public sealed class PercentageDiscountPolicy : IDiscountPolicy
{
    public string Name { get; }
    public decimal Percentage { get; }

    public PercentageDiscountPolicy(string name, decimal percentage)
    {
        if (percentage is <= 0m or >= 100m)
        {
            throw new ArgumentOutOfRangeException(nameof(percentage), "Percentage must be between 0 and 100.");
        }

        Name = name;
        Percentage = percentage;
    }

    public bool IsApplicable(Customer customer, WorkshopSession session) => true;

    public Money Apply(Money currentPrice, Customer customer, WorkshopSession session)
    {
        decimal factor = (100m - Percentage) / 100m;
        return currentPrice * factor;
    }
}
