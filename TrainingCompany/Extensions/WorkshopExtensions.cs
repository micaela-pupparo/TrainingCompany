using TrainingCompany.Models;

namespace TrainingCompany.Extensions;

public static class WorkshopExtensions
{
    public static bool OverlapsWith(this WorkshopSession left, WorkshopSession right)
    {
        return left.StartAt < right.EndAt && right.StartAt < left.EndAt;
    }

    public static string ToDisplay(this Money money) => $"{money.Currency} {money.Amount:F2}";

    public static bool IsActive(this Booking booking) => booking.Status != BookingStatus.Cancelled;
}
