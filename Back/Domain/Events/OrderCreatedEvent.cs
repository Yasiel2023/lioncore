using Domain.Entities;

namespace Domain.Events;

public class OrderCreatedEvent : BaseDomainEvent
{
    public Order Order { get; }

    public OrderCreatedEvent(Order order)
    {
        Order = order;
    }
}

