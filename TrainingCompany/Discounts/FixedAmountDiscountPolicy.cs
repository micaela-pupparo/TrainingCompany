using TrainingCompany.Models;

namespace TrainingCompany.Discounts;

public sealed class FixedAmountDiscountPolicy : IDiscountPolicy
{
    public string Name { get; }
    private readonly Money _amount;

    public FixedAmountDiscountPolicy(string name, Money amount)
    {
        Name = name;
        _amount = amount;
    }

    public bool IsApplicable(Customer customer, WorkshopSession session) => session.BasePrice.Amount >= _amount.Amount;

    public Money Apply(Money currentPrice, Customer customer, WorkshopSession session)
    {
        Money discounted = currentPrice - _amount;
        return discounted.Amount < 0m ? Money.Zero(currentPrice.Currency) : discounted;
    }
}
