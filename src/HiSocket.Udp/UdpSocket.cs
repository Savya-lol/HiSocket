/***************************************************************
 * Description: Udp socket
 * 
 * Documents: https://github.com/hiram3512/HiSocket
 * Support: hiramtan@live.com
***************************************************************/

using System;
using System.Net;
using System.Net.Sockets;

namespace HiSocket.Udp
{
    public class UdpSocket : IUdpSocket
    {
        public UdpClient Client { get; private set; }

        /// <summary>
        /// trigger when connecting
        /// </summary>
        public event Action OnConnecting;

        /// <summary>
        /// trigger when connected
        /// </summary>
        public event Action OnConnected;

        /// <summary>
        /// trigger when disconnected
        /// </summary>
        public event Action OnDisconnected;

        /// <summary>
        /// when exception
        /// </summary>
        public event Action<Exception> OnException;

        /// <summary>
        /// trigger when get bytes from remote
        /// </summary>
        public event Action<byte[], IPEndPoint> OnReceiveBytes;

        /// <summary>
        /// trigger when send bytes to remote
        /// </summary>
        public event Action<byte[], IPEndPoint> OnSendBytes;

        private bool isReceiving;

        public UdpSocket()
        {
            Client = new UdpClient();
        }

        public void Bind(IPEndPoint localEndPoint)
        {
            try
            {
                if (Client == null)
                {
                    Client = new UdpClient();
                }
                Client.Client.Bind(localEndPoint);
            }
            catch (Exception e)
            {
                ExceptionEvent(e);
            }
        }

        public void Bind(int port)
        {
            try
            {
                Client?.Close();
                Client?.Dispose();
                Client = new UdpClient(port);
            }
            catch (Exception e)
            {
                ExceptionEvent(e);
            }
        }

        public void Connect(string host, int port)
        {
            ConnectingEvent();
            try
            {
                Client.Connect(host, port);
            }
            catch (Exception e)
            {
                ExceptionEvent(e);
                return;
            }
            ConnectedEvent();
        }

        public void Connect(IPEndPoint remoteEndPoint)
        {
            ConnectingEvent();
            try
            {
                Client.Connect(remoteEndPoint);
            }
            catch (Exception e)
            {
                ExceptionEvent(e);
                return;
            }
            ConnectedEvent();
        }

        public void SendBytes(byte[] bytes)
        {
            SendBytes(bytes, 0, bytes == null ? 0 : bytes.Length);
        }

        public void SendBytes(byte[] bytes, int index, int length)
        {
            try
            {
                if (bytes == null || bytes.Length == 0)
                {
                    ExceptionEvent(new Exception("bytes null or empty"));
                    return;
                }
                if (index < 0 || length < 0 || index + length > bytes.Length)
                {
                    ExceptionEvent(new Exception("index/length error"));
                    return;
                }
                if (Client == null)
                {
                    ExceptionEvent(new InvalidOperationException("udp client not initialized"));
                    return;
                }
                byte[] data;
                if (index == 0 && length == bytes.Length)
                {
                    data = bytes;
                }
                else
                {
                    data = new byte[length];
                    Array.Copy(bytes, index, data, 0, length);
                }
                Client.Send(data, data.Length);
                SendBytesEvent(data, Client.Client.RemoteEndPoint as IPEndPoint);
            }
            catch (Exception e)
            {
                ExceptionEvent(e);
            }
        }

        public void SendBytes(byte[] bytes, IPEndPoint remoteEndPoint)
        {
            try
            {
                if (bytes == null || bytes.Length == 0)
                {
                    ExceptionEvent(new Exception("bytes null or empty"));
                    return;
                }
                if (Client == null)
                {
                    ExceptionEvent(new InvalidOperationException("udp client not initialized"));
                    return;
                }
                Client.Send(bytes, bytes.Length, remoteEndPoint);
                SendBytesEvent(bytes, remoteEndPoint);
            }
            catch (Exception e)
            {
                ExceptionEvent(e);
            }
        }

        public void StartReceive()
        {
            if (isReceiving)
            {
                return;
            }
            isReceiving = true;
            BeginReceive();
        }

        public void StopReceive()
        {
            isReceiving = false;
        }

        public void Disconnect()
        {
            try
            {
                StopReceive();
                Client?.Close();
            }
            catch (Exception e)
            {
                ExceptionEvent(e);
                return;
            }
            DisconnectedEvent();
        }

        public void Dispose()
        {
            Disconnect();
            Client?.Dispose();
            Client = null;
        }

        private void BeginReceive()
        {
            try
            {
                if (!isReceiving || Client == null)
                {
                    return;
                }
                Client.BeginReceive(ReceiveCallback, null);
            }
            catch (Exception e)
            {
                ExceptionEvent(e);
            }
        }

        private void ReceiveCallback(IAsyncResult ar)
        {
            IPEndPoint remote = new IPEndPoint(IPAddress.Any, 0);
            try
            {
                if (!isReceiving || Client == null)
                {
                    return;
                }
                byte[] data = Client.EndReceive(ar, ref remote);
                ReceiveBytesEvent(data, remote);
            }
            catch (ObjectDisposedException)
            {
                return;
            }
            catch (Exception e)
            {
                ExceptionEvent(e);
            }
            finally
            {
                if (isReceiving)
                {
                    BeginReceive();
                }
            }
        }

        private void ConnectingEvent()
        {
            if (OnConnecting != null)
            {
                OnConnecting();
            }
        }

        private void ConnectedEvent()
        {
            if (OnConnected != null)
            {
                OnConnected();
            }
        }

        private void DisconnectedEvent()
        {
            if (OnDisconnected != null)
            {
                OnDisconnected();
            }
        }

        private void ExceptionEvent(Exception ex)
        {
            if (OnException != null)
            {
                OnException(ex);
            }
        }

        private void ReceiveBytesEvent(byte[] data, IPEndPoint remoteEndPoint)
        {
            if (OnReceiveBytes != null)
            {
                OnReceiveBytes(data, remoteEndPoint);
            }
        }

        private void SendBytesEvent(byte[] data, IPEndPoint remoteEndPoint)
        {
            if (OnSendBytes != null)
            {
                OnSendBytes(data, remoteEndPoint);
            }
        }
    }
}
