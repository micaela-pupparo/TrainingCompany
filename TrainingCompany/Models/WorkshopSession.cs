namespace TrainingCompany.Models;

public sealed record WorkshopSession(Guid Id, string Title, DateTime StartAt, DateTime EndAt, Money BasePrice, int Capacity) : IEntity
{
    public TimeSpan Duration => EndAt - StartAt;
}
