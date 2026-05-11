namespace Logger.core;

public sealed class ClientPool
{
    private static readonly Lazy<ClientPool> Lazy = new(() => new ClientPool());
    public static ClientPool Instance => Lazy.Value;

    private readonly List<Client> _clients = [];
    private readonly object _lock = new();

    private ClientPool() { }

    public void AddClient(Client client)
    {
        lock (_lock) _clients.Add(client);
    }

    public void RemoveClient(Client client)
    {
        lock (_lock) _clients.Remove(client);
    }

    public void Broadcast(string message)
    {
        List<Client> snapshot;
        lock (_lock) snapshot = [.._clients];
        foreach (var c in snapshot)
            c.Send(message);
    }
}