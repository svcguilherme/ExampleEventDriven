using EventDrivenDemo.Composition;
using EventDrivenDemo.Events;
using EventDrivenDemo.Messaging;
using System;

namespace ExampleEventDriven.src
{
    internal class Program
    {

        static void Main(string[] args)
        {

            var bus = new EventBus();

            DependencyConfig.Configure(bus);

            var evt = new OrderCreatedEvent(
                Guid.NewGuid(),
                "customer@email.com"
            );

            foreach (var reg in bus.Handlers)
            {
                Console.WriteLine($"Registered handler: {reg.GetType().FullName}");
            }

            bus.Publish(evt);
        }
    }
}
