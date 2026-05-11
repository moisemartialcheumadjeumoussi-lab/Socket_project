using System;
using System.Net;
using System.Net.Sockets;
using System.Threading;
class server
{
    private static Socket StartServer()
    {
        IPHostEntry ipHost = Dns.GetHostEntry(Dns.GetHostName());
        IPAddress ipAddr = ipHost.AddressList[0];
        IPEndPoint localEndPoint = new IPEndPoint(ipAddr, 1200);
        Socket sender = new Socket(ipAddr.AddressFamily, SocketType.Stream, ProtocolType.Tcp);
        sender.Connect (localEndPoint);
        Thread.Sleep(4000);
        
        sender.Close();
        
        return sender;
    }

    private static Socket AcceptConnection(Socket socket)
    {
        IPHostEntry ipHost = Dns.GetHostEntry(Dns.GetHostName());
        IPAddress ipAddr = ipHost.AddressList[0];
        IPEndPoint localEndPoint = new IPEndPoint(ipAddr, 11111) ;
        Socket client = new Socket(ipAddr.AddressFamily,SocketType.Stream, ProtocolType.Tcp);
        
        client.Connect(localEndPoint);
        Thread.Sleep(4000);
        
        client.Close();
        return client;
    }

    static void Main(string[] args)
    {
        
        Socket a = StartServer();
    }
}