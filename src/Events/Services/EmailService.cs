using EventDrivenDemo.Events;

namespace EventDrivenDemo.Services;

public sealed class EmailService
{
    public void SendOrderCreatedEmail(OrderCreatedEvent evt)
    {
        Console.WriteLine($"Email sent to {evt.CustomerEmail} for order {evt.OrderId}");
    }
}