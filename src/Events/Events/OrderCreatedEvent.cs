namespace EventDrivenDemo.Events;

public sealed class OrderCreatedEvent
{
    public Guid OrderId { get; }
    public string CustomerEmail { get; }

    public OrderCreatedEvent(Guid orderId, string customerEmail)
    {
        OrderId = orderId;
        CustomerEmail = customerEmail;
    }
}