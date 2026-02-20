using EventDrivenDemo.Events;

namespace EventDrivenDemo.Services;

public sealed class InventoryService
{
    public void UpdateStock(OrderCreatedEvent evt)
    {
        Console.WriteLine($"Stock updated for order {evt.OrderId}");
    }
}