using TrainingCompany.Models;

namespace TrainingCompany.Discounts;

public interface IDiscountPolicy
{
    string Name { get; }
    bool IsApplicable(Customer customer, WorkshopSession session);
    Money Apply(Money currentPrice, Customer customer, WorkshopSession session);
}
