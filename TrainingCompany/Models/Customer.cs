namespace TrainingCompany.Models;

public sealed record Customer(Guid Id, string Name, string Email, string? PhoneNumber, bool IsVip) : IEntity;
