using System.Dynamic;
using TrainingCompany.Delegates;
using TrainingCompany.Discounts;
using TrainingCompany.Exceptions;
using TrainingCompany.Extensions;
using TrainingCompany.Models;
using TrainingCompany.Notifications;
using TrainingCompany.Payments;
using TrainingCompany.Repositories;
using TrainingCompany.Services;
using TrainingCompany.Utilities;

namespace TrainingCompany.Demo;

public static class Demo
{
    public static async Task RunAsync()
    {
        Console.WriteLine("Workshop Booking & Notification System");
        Console.WriteLine(new string('-', 60));

        // Arrays are used for initial seed payloads.
        Customer[] customerSeed =
        [
            new Customer(Guid.NewGuid(), "Ava Carter", "ava@trainingco.test", "+1-555-0100", false),
            new Customer(Guid.NewGuid(), "Noah Diaz", "noah@trainingco.test", null, true),
            new Customer(Guid.NewGuid(), "Mia Patel", "mia@trainingco.test", "+1-555-0102", false)
        ];

        DateTime day = DateTime.Today.AddDays(1);
        WorkshopSession[] sessionSeed =
        [
            new WorkshopSession(Guid.NewGuid(), "C# Foundations", day.AddHours(9), day.AddHours(11), new Money(120m), 2),
            new WorkshopSession(Guid.NewGuid(), "Async Deep Dive", day.AddHours(10), day.AddHours(12), new Money(160m), 3),
            new WorkshopSession(Guid.NewGuid(), "LINQ in Practice", day.AddHours(13), day.AddHours(15), new Money(140m), 4)
        ];

        IRepository<Customer> customerRepo = new InMemoryRepository<Customer>();
        IRepository<WorkshopSession> sessionRepo = new InMemoryRepository<WorkshopSession>();
        IRepository<Booking> bookingRepo = new InMemoryRepository<Booking>();

        foreach (Customer customer in customerSeed)
        {
            await customerRepo.AddAsync(customer);
        }

        foreach (WorkshopSession session in sessionSeed)
        {
            await sessionRepo.AddAsync(session);
        }

        IDiscountPolicy[] discountPolicies =
        [
            new PercentageDiscountPolicy("Spring Promo", 10m),
            new VipDiscountPolicy(15m),
            new FixedAmountDiscountPolicy("Coupon-5", new Money(5m))
        ];

        INotificationChannel[] channels =
        [
            new ConsoleNotificationChannel(),
            new EmailNotificationChannel(),
            new SmsNotificationChannel()
        ];

        INotificationService notifications = new NotificationService(channels);
        BookingService bookingService = new BookingService(customerRepo, sessionRepo, bookingRepo, notifications);

        // Delegate + lambda: configure a rule that filters active bookings.
        Rule<Booking> activeRule = booking => booking.Status != BookingStatus.Cancelled;

        // Events + event handlers.
        bookingService.BookingCreated += async (_, args) =>
        {
            Console.WriteLine($"[EVENT] Booking created: {args.BookingId} / {args.CustomerName} / {args.FinalPrice.ToDisplay()}");

            dynamic metadata = new ExpandoObject();
            metadata.CustomerName = args.CustomerName;
            metadata.SessionTitle = args.SessionTitle;
            metadata.Status = args.Status;

            string message = DynamicTemplateRenderer.Render("Template => {CustomerName} booked {SessionTitle} ({Status})", metadata);
            await notifications.NotifyAsync(new NotificationMessage(args.CustomerEmail, message));
        };

        bookingService.BookingCancelled += async (_, args) =>
        {
            Console.WriteLine($"[EVENT] Booking cancelled: {args.BookingId} / {args.CustomerName}");
            await notifications.NotifyAsync(new NotificationMessage(args.CustomerEmail, $"Your booking for {args.SessionTitle} was cancelled."));
        };

        bookingService.PaymentProcessed += (_, args) =>
        {
            Console.WriteLine($"[EVENT] Payment processed by {args.Method} -> {args.TransactionId} / success={args.Success}");
        };

        Console.WriteLine("\nCreating bookings...");
        PaymentMethod card = new CreditCardPaymentMethod("4111111111111111", "Ava Carter", "12/29");
        PaymentMethod bank = new BankTransferPaymentMethod("BANK-TR-77889");
        PaymentMethod wallet = new DigitalWalletPaymentMethod("NOAH-WALLET", "FastWallet");

        Booking booking1 = await bookingService.CreateBookingAsync(
            customerSeed[0],
            sessionSeed[0],
            card,
            discountPolicies,
            new BookingOptions(Metadata: new Dictionary<string, object?> { ["Campaign"] = "MarchBoost" }));

        Booking booking2 = await bookingService.CreateBookingAsync(
            customerSeed[1].Id,
            sessionSeed[2].Id,
            wallet,
            discountPolicies,
            new BookingOptions(Metadata: new Dictionary<string, object?> { ["Campaign"] = "VIP-Days" }));

        Booking booking3 = await bookingService.CreateBookingAsync(
            customerSeed[2].Id,
            sessionSeed[0].Id,
            bank,
            [new FixedAmountDiscountPolicy("EarlyBird", new Money(20m))],
            null);

        Console.WriteLine("\nAttempting overlapping booking (should fail)...");
        try
        {
            _ = await bookingService.CreateBookingAsync(
                customerSeed[0].Id,
                sessionSeed[1].Id,
                card,
                discountPolicies,
                null);
        }
        catch (BookingConflictException ex)
        {
            Console.WriteLine($"[EXPECTED] Conflict blocked: {ex.Message}");
        }

        Console.WriteLine("\nCancelling one booking...");
        await bookingService.CancelBookingAsync(booking3.Id, "Customer requested cancellation");

        Console.WriteLine("\nQuery outputs");
        Console.WriteLine(new string('-', 60));

        Money totalRevenue = await bookingService.GetTotalRevenueAsync();
        Console.WriteLine($"Total revenue (paid only): {totalRevenue.ToDisplay()}");

        List<CustomerRevenue> topCustomers = await bookingService.GetTopCustomersAsync(2);
        Console.WriteLine("Top customers:");
        foreach (CustomerRevenue top in topCustomers)
        {
            Console.WriteLine($"- {top.CustomerName}: {top.Revenue.ToDisplay()} ({top.BookingCount} paid bookings)");
        }

        DateTime from = day.AddHours(8);
        DateTime to = day.AddHours(16);

        List<Booking> confirmedOrPaid = await bookingService.GetBookingsByStatusAndDateAsync(BookingStatus.Paid, from, to);
        Console.WriteLine($"Paid bookings in range: {confirmedOrPaid.Count}");

        List<Booking> activeBookings = GenericUtilities.Filter(await bookingRepo.GetAllAsync(), activeRule);
        Console.WriteLine($"Active bookings (delegate-driven utility): {activeBookings.Count}");

        // Explicit switch to satisfy branching requirement and display status labels.
        foreach (Booking booking in await bookingRepo.GetAllAsync())
        {
            string label = booking.Status switch
            {
                BookingStatus.Pending => "Pending",
                BookingStatus.Confirmed => "Confirmed",
                BookingStatus.Paid => "Paid",
                BookingStatus.Cancelled => "Cancelled",
                _ => "Unknown"
            };

            Console.WriteLine($"Booking {booking.Id} -> {label} / {booking.FinalPrice.ToDisplay()}");
        }
    }
}
