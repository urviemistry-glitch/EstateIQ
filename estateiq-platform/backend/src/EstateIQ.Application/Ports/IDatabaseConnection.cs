namespace EstateIQ.Application.Ports;

/// <summary>
/// Verifies that the configured persistence store can be reached.
/// Implementations live in Infrastructure; application code depends only on this port.
/// </summary>
public interface IDatabaseConnection
{
    Task CanConnectAsync(CancellationToken cancellationToken = default);
}
