/***************************************************************
 * Description: Block buffer for reuse array
 * 
 * Documents: https://github.com/hiram3512/HiSocket
 * Support: hiramtan@live.com
***************************************************************/

using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using System.Threading.Tasks;

namespace HiSocket.Udp.Test
{
    [TestClass]
    public class UnitTest1
    {
        [TestMethod]
        public async Task SendBytesToServerTest()
        {
            using var server = new UdpClient(0);
            int port = ((IPEndPoint)server.Client.LocalEndPoint).Port;
            var receiveTask = server.ReceiveAsync();

            var client = new UdpSocket();
            client.Connect("127.0.0.1", port);
            var payload = new byte[] { 1, 2, 3 };
            client.SendBytes(payload);

            var completed = await Task.WhenAny(receiveTask, Task.Delay(2000));
            Assert.AreSame(receiveTask, completed, "timeout waiting for server receive");
            var result = await receiveTask;
            CollectionAssert.AreEqual(payload, result.Buffer);

            client.Dispose();
        }

        [TestMethod]
        public void ReceiveBytesFromServerTest()
        {
            using var server = new UdpClient(0);
            var evt = new AutoResetEvent(false);
            byte[] received = null;

            var client = new UdpSocket();
            client.Bind(0);
            client.OnReceiveBytes += (data, remote) =>
            {
                received = data;
                evt.Set();
            };
            client.StartReceive();

            var clientPort = ((IPEndPoint)client.Client.Client.LocalEndPoint).Port;
            var payload = new byte[] { 7, 8 };
            server.Send(payload, payload.Length, new IPEndPoint(IPAddress.Loopback, clientPort));

            Assert.IsTrue(evt.WaitOne(2000), "timeout waiting for client receive");
            CollectionAssert.AreEqual(payload, received);

            client.Dispose();
        }

        [TestMethod]
        public void SendBytesEventTest()
        {
            using var server = new UdpClient(0);
            int port = ((IPEndPoint)server.Client.LocalEndPoint).Port;
            var evt = new AutoResetEvent(false);
            byte[] sent = null;
            IPEndPoint remoteEndpoint = null;

            var client = new UdpSocket();
            client.OnSendBytes += (data, remote) =>
            {
                sent = data;
                remoteEndpoint = remote;
                evt.Set();
            };
            client.Connect("127.0.0.1", port);
            var payload = new byte[] { 4, 5, 6 };
            client.SendBytes(payload);

            Assert.IsTrue(evt.WaitOne(2000), "timeout waiting for send event");
            CollectionAssert.AreEqual(payload, sent);
            Assert.IsNotNull(remoteEndpoint);
            Assert.AreEqual(port, remoteEndpoint.Port);

            client.Dispose();
        }
    }
}
