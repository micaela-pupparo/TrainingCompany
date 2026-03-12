using TrainingCompany.Services;

namespace TrainingCompany.Delegates;

public delegate Task AsyncBookingEventHandler(object? sender, BookingEventArgs args);
