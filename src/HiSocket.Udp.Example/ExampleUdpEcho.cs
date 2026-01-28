/***************************************************************
 * Description: Udp echo example
 * 
 * Documents: https://github.com/hiram3512/HiSocket
 * Support: hiramtan@live.com
***************************************************************/

using System;
using System.Net;

namespace HiSocket.Udp.Example
{
    public class ExampleUdpEcho
    {
        public UdpSocket Server { get; private set; }
        public UdpSocket Client { get; private set; }

        public void StartServer(int port)
        {
            Server = new UdpSocket();
            Server.Bind(port);
            Server.OnReceiveBytes += (data, remote) =>
            {
                Server.SendBytes(data, remote);
                Console.WriteLine("Server echoed " + data.Length + " bytes to " + remote);
            };
            Server.OnException += (e) => Console.WriteLine(e.ToString());
            Server.StartReceive();
        }

        public void StopServer()
        {
            Server?.Dispose();
            Server = null;
        }

        public void StartClient(string host, int port)
        {
            Client = new UdpSocket();
            Client.Connect(host, port);
            Client.OnReceiveBytes += (data, remote) =>
            {
                Console.WriteLine("Client received " + data.Length + " bytes from " + remote);
            };
            Client.OnException += (e) => Console.WriteLine(e.ToString());
            Client.StartReceive();
        }

        public void StopClient()
        {
            Client?.Dispose();
            Client = null;
        }

        public void SendFromClient(byte[] data)
        {
            Client?.SendBytes(data);
        }

        public static void QuickDemo()
        {
            var demo = new ExampleUdpEcho();
            demo.StartServer(9000);
            demo.StartClient("127.0.0.1", 9000);
            demo.SendFromClient(new byte[] { 1, 2, 3, 4 });
        }
    }
}
