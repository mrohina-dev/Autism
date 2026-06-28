namespace Autisem.Domain.Common;

public interface IDomainEvent
{
    DateTimeOffset OccurredAt { get; }
}

