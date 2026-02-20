using EventDrivenDemo.Events;
using EventDrivenDemo.Messaging;
using EventDrivenDemo.Services;

namespace EventDrivenDemo.Composition;

public static class DependencyConfig
{
    public static void Configure(EventBus bus)
    {
        var emailService = new EmailService();
        var inventoryService = new InventoryService();

        bus.Subscribe<OrderCreatedEvent>(emailService.SendOrderCreatedEmail);
        bus.Subscribe<OrderCreatedEvent>(inventoryService.UpdateStock);
    }
}