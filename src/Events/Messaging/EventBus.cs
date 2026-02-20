namespace EventDrivenDemo.Messaging;

public sealed class EventBus
{
    private readonly Dictionary<Type, List<Action<object>>> _handlers = new();
        
    public void Subscribe<TEvent>(Action<TEvent> handler)
    {
        var type = typeof(TEvent);

        if (!_handlers.TryGetValue(type, out var list))
        {
            list = new List<Action<object>>();
            _handlers[type] = list;
        }

        list.Add(e => handler((TEvent)e));
    }

    public void Publish<TEvent>(TEvent @event)
    {
        var type = typeof(TEvent);

        if (!_handlers.TryGetValue(type, out var list))
            return;

        foreach (var handler in list)
            handler(@event!);
    }

    public IEnumerable<Action<object>> Handlers => _handlers.Values.SelectMany(list => list);
}