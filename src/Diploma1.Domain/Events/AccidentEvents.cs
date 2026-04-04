namespace Diploma1.Domain.Events;

/// <summary>
/// Событие: зарегистрирован несчастный случай (инкремент счётчика).
/// </summary>
public sealed class AccidentRegisteredEvent : DomainEvent
{
    public int NewCount { get; }
    public string RegisteredByEmail { get; }

    public AccidentRegisteredEvent(int newCount, string registeredByEmail)
    {
        NewCount = newCount;
        RegisteredByEmail = registeredByEmail;
    }

    public override string ToString()
        => $"AccidentRegistered: Count={NewCount}, By={RegisteredByEmail}";
}

/// <summary>
/// Событие: счётчик несчастных случаев сброшен.
/// </summary>
public sealed class AccidentCounterResetEvent : DomainEvent
{
    public int PreviousCount { get; }
    public string ResetByEmail { get; }

    public AccidentCounterResetEvent(int previousCount, string resetByEmail)
    {
        PreviousCount = previousCount;
        ResetByEmail = resetByEmail;
    }

    public override string ToString()
        => $"AccidentCounterReset: PreviousCount={PreviousCount}, By={ResetByEmail}";
}
