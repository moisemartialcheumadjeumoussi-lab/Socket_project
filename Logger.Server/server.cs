using System.Net;
using System.Net.Sockets;
using Logger.core;

public class Server
{
    public static void Main()
    {
        int serverPort = 8080;
        IPAddress serverAddress = IPAddress.Any;
        TcpListener serverSocket = new(serverAddress, serverPort);

        try
        {
            serverSocket.Start();
            Console.WriteLine("Serveur démarré");

            while (true)
            {
                TcpClient client = serverSocket.AcceptTcpClient();
                Client c = new Client(client);
                ClientPool.Instance.AddClient(c);
                
                Thread thread = new(c.Live);
                thread.Start();
            }
        }
        catch (Exception e)
        {
            Console.WriteLine("Erreur : " + e.Message);
        }
        finally
        {
            serverSocket.Stop();
        }
    }
}