using System;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using System.Threading.Tasks;
using Serilog;
using Uranium.Game.Enum;
using Uranium.Messages.Outgoing.GameServer;
using Uranium.Messages.Outgoing.GameServer.Character;

namespace Uranium.Net
{
    public class ConnectionListener
    {
        private readonly Socket _socket;
        private bool _listening;

        public ConnectionListener(int maxSimultaneousConnections, int port)
        {
            Connections = new Connection[maxSimultaneousConnections];

            _socket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);

            _socket.Bind(new IPEndPoint(IPAddress.Any, port));
            _socket.Listen(1000);

            WaitForNextConnection();

            _listening = true;

            var unloader = new Task(Unloader);
            unloader.Start();
        }

        public Connection[] Connections { get; }

        private void WaitForNextConnection()
        {
            _socket.BeginAccept(NewConnectionRequest, _socket);
        }

        private void NewConnectionRequest(IAsyncResult result)
        {
            if (!_listening) return;
            try
            {
                var freeSocketSlot = Array.IndexOf(Connections, null);
                if (freeSocketSlot <= -1) return;

                var socket = ((Socket)result.AsyncState).EndAccept(result);

                var connection = new Connection(freeSocketSlot, socket, this);

                Connections[freeSocketSlot] = connection;
                connection.Start();

                Log.Debug("[{0}] Creating Connection [{1}] [{2}]", "ConnectionListener", connection.Id, connection.IpAddress);
            }
            catch (Exception ex)
            {
                Log.Error(ex, "[TCPListener.OnRequest]");
            }
            finally
            {
                WaitForNextConnection();
            }
        }

        public void DropConnection(Connection connection)
        {
            Log.Debug("[{0}] [{1}] Dropping Connection [{2}] [{3}]", "ConnectionListener", connection.ServerType, connection.Id, connection.IpAddress);

            if (connection.ServerType == ServerEnum.Game && connection.User != null)
                connection.User.Shutdown();
            else
                connection.Shutdown();
            Connections[connection.Id] = null;
        }

        public void Shutdown()
        {
            _listening = false;

            foreach (var socket in Connections.Where(connection => connection != null))
            {
                if (socket.ServerType == ServerEnum.Game)
                    socket.SendData(new Error().AddCode(ErrorEnum.ServerUnavailable));

                socket.Shutdown();
            }

            try
            {
                if (_socket.Connected)
                {
                    _socket.Shutdown(SocketShutdown.Both);
                }
            }
            catch (Exception e)
            {
                Log.Error(e, "ConnectionListenner");
            }
            finally
            {
                _socket.Close();
            }
        }

        private void Unloader()
        {
            while (_listening)
            {
                try
                {
                    foreach (var connection in Connections.Where(client => client != null))
                        if (connection.PongOk)
                            connection.PongOk = false;
                        else
                            DropConnection(connection);
                }
                catch (Exception ex)
                {
                    Log.Error(ex, "ThreadException");
                }

                Thread.Sleep(60 * 1000); // 1 минута
            }
        }
    }
}