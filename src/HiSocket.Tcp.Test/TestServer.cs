/***************************************************************
 * Description: Block buffer for reuse array
 * 
 * Documents: https://github.com/hiram3512/HiSocket
 * Support: hiramtan@live.com
***************************************************************/

using System;
using System.Net;
using System.Net.Sockets;
using System.Threading;

namespace HiSocket.Tcp.Test
{
    public class TestServer
    {
        private Socket socket;
        private bool isOn = true;
        public int Port { get; private set; }
        public TestServer()
        {
            IPEndPoint iep = new IPEndPoint(IPAddress.Loopback, 0);
            socket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
            socket.Bind(iep);
            Port = ((IPEndPoint)socket.LocalEndPoint).Port;
            socket.Listen(5);
            socket.NoDelay = true;
            new Thread(Watcher) { IsBackground = true }.Start();
        }
        void Watcher()
        {
            byte[] buffer = new byte[1 << 16];
            try
            {
                while (isOn)
                {
                    Socket client = null;
                    try
                    {
                        client = socket.Accept();
                    }
                    catch (SocketException)
                    {
                        if (!isOn)
                        {
                            break;
                        }
                        continue;
                    }
                    while (isOn)
                    {
                        int length = 0;
                        try
                        {
                            length = client.Receive(buffer);
                        }
                        catch (SocketException)
                        {
                            break;
                        }
                        if (length <= 0)
                        {
                            break;
                        }
                        byte[] toSend = new byte[length];
                        Array.Copy(buffer, 0, toSend, 0, toSend.Length);
                        client.Send(toSend);
                    }
                    try
                    {
                        client?.Close();
                    }
                    catch
                    {
                    }
                }
            }
            catch
            {
            }
        }

        public void Close()
        {
            isOn = false;
            try
            {
                socket?.Close();
            }
            catch
            {
            }
            socket = null;
        }
    }
}
