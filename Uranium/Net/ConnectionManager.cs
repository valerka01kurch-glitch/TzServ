using System;
using System.Collections.Generic;
using System.Linq;
using Serilog;
using Uranium.Game.Enum;
using Uranium.Game.Users;
using Uranium.Messages.Outgoing.GameServer;
using Uranium.Messages.Outgoing.GameServer.Character;

namespace Uranium.Net
{
    public static class ConnectionManager
    {
        private static ConnectionListener _mainConnectionListener;
        private static ConnectionListener _privacyConnectionListener;

        public static void Initialize()
        {
            DateTime taskStarted = DateTime.Now;

            int maxSimultaneousConnections = int.Parse(Uranium.Configuration["serverSettings:maxSimultaneousConnections"]);

            _mainConnectionListener = new ConnectionListener(maxSimultaneousConnections, 5190);
            _privacyConnectionListener = new ConnectionListener(maxSimultaneousConnections, 843);

            Log.Information("[{0}] Loaded in {1}", "NET", DateTime.Now - taskStarted);
        }

        public static void Shutdown()
        {
            DateTime taskStarted = DateTime.Now;

            _privacyConnectionListener.Shutdown();
            _mainConnectionListener.Shutdown();

            Log.Information("[{0}] Shut down in {1}", "NET", DateTime.Now - taskStarted);
        }

        public static int ConnectionsCount => _mainConnectionListener.Connections.Count(connection => connection != null);

        public static IEnumerable<Connection> GetGameConnections()
        {
            return _mainConnectionListener.Connections.Where(connection =>
                connection?.User != null && connection.ServerType == ServerEnum.Game);
        }

        public static IEnumerable<Connection> GetChatConnections()
        {
            return _mainConnectionListener.Connections.Where(connection =>
                connection?.User != null && connection.ServerType == ServerEnum.Chat);
        }

        public static void BindUserToConnection(Connection connection, User user)
        {
            var packet = new Error().AddCode(ErrorEnum.ConcurrentLogin);
            foreach (var concurrentConnection in _mainConnectionListener.Connections.Where(c =>
                c != null && c.ServerType == connection.ServerType && c.User == user))
            {
                concurrentConnection.SendData(packet);
                _mainConnectionListener.DropConnection(connection);
            }

            switch (connection.ServerType)
            {
                case ServerEnum.Game:
                    user.Connection = connection;
                    break;
                case ServerEnum.Chat:
                    user.ChatConnection = connection;
                    break;
            }

            connection.User = user;
        }
    }
}