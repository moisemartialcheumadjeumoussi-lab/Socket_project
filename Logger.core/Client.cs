namespace Logger.core;

using System.Net.Sockets;

public class Client
{
    public string Name { get; private set; } = "User";

    private readonly TcpClient _client;
    private StreamWriter? _writer;
    private readonly object _writeLock = new();

    public Client(TcpClient client) => _client = client;

    public void Send(string message)
    {
        lock (_writeLock)
        {
            try { _writer?.WriteLine(message); }
            catch (Exception e)
            {
                Console.WriteLine("Erreur : " + e.Message);
            }
        }
    }

    public void Live()
    {
        using NetworkStream stream = _client.GetStream();
        using StreamReader reader = new(stream);
        lock (_writeLock)
        {
            _writer = new StreamWriter(stream) { AutoFlush = true };
        }

        try
        {
            Name = reader.ReadLine() ?? "User";
            Log($"{Name} connecté");
            

            string? line;
            while ((line = reader.ReadLine()) != null)
            {
                var msg = $"[{Name}] : {line} > {line.ToUpper()}";
                Log(msg);
            }
        }
        catch (Exception e)
        {
            Console.WriteLine("Erreur : " + e.Message);
        }
        finally
        {
            ClientPool.Instance.RemoveClient(this);
            Log($"{Name} déconnecté");
            lock (_writeLock)
            {
                _writer?.Dispose();
            }
            _client.Close();
        }
    }

    public void Log(string message)
    {
        Console.WriteLine(message);
        ClientPool.Instance.Broadcast(message);
    }
}