/***************************************************************
 * Description: Udp socket interface
 * 
 * Documents: https://github.com/hiram3512/HiSocket
 * Support: hiramtan@live.com
***************************************************************/

using System;
using System.Net;
using System.Net.Sockets;

namespace HiSocket.Udp
{
    /// <summary>
    /// Udp socket interface
    /// </summary>
    public interface IUdpSocket : IDisposable
    {
        /// <summary>
        /// Udp client instance
        /// </summary>
        UdpClient Client { get; }

        /// <summary>
        /// when connecting
        /// </summary>
        event Action OnConnecting;

        /// <summary>
        /// when connected
        /// </summary>
        event Action OnConnected;

        /// <summary>
        /// when disconnected
        /// </summary>
        event Action OnDisconnected;

        /// <summary>
        /// when exception
        /// </summary>
        event Action<Exception> OnException;

        /// <summary>
        /// trigger when get bytes from remote
        /// </summary>
        event Action<byte[], IPEndPoint> OnReceiveBytes;

        /// <summary>
        /// trigger when send bytes to remote
        /// </summary>
        event Action<byte[], IPEndPoint> OnSendBytes;

        /// <summary>
        /// Bind to local endpoint
        /// </summary>
        void Bind(IPEndPoint localEndPoint);

        /// <summary>
        /// Bind to local port
        /// </summary>
        void Bind(int port);

        /// <summary>
        /// Connect to remote host
        /// </summary>
        void Connect(string host, int port);

        /// <summary>
        /// Connect to remote endpoint
        /// </summary>
        void Connect(IPEndPoint remoteEndPoint);

        /// <summary>
        /// Send bytes to connected remote
        /// </summary>
        void SendBytes(byte[] bytes);

        /// <summary>
        /// Send bytes to connected remote
        /// </summary>
        void SendBytes(byte[] bytes, int index, int length);

        /// <summary>
        /// Send bytes to specified remote endpoint
        /// </summary>
        void SendBytes(byte[] bytes, IPEndPoint remoteEndPoint);

        /// <summary>
        /// Start receive loop
        /// </summary>
        void StartReceive();

        /// <summary>
        /// Stop receive loop
        /// </summary>
        void StopReceive();

        /// <summary>
        /// Disconnect
        /// </summary>
        void Disconnect();
    }
}
