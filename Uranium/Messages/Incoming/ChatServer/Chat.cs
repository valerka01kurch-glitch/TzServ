using Uranium.Game.Chat;
using Uranium.Game.Enum;
using Uranium.Game.Users;
using Uranium.Messages.Outgoing.ChatServer;
using Uranium.Net;

namespace Uranium.Messages.Incoming.ChatServer
{
    internal class Chat : PacketIn
    {
        public override void Handle()
        {
            var login = XElement.Attribute("l")?.Value;
            var session = XElement.Attribute("ses")?.Value;

            if (login != null)
            {
                Connection.ServerType = ServerEnum.Chat;

                var user = UserManager.UserGet(login);

                if (user == null || user.SessionId != session)
                    return;

                ConnectionManager.BindUserToConnection(Connection, user);

                Connection.SendData(new S().AddT("Administration", "<strong>Добро пожаловать!</strong>",
                    (short)ChatColorEnum.VeryDarkLimeGreen, true, true));

                ChatManager.GetChatRoom(user).AddToChatRoom(user);
            }
            else
            {
                Connection.SendData(
                    new Outgoing.ChatServer.Chat().AddServer(Uranium.Configuration["serverSettings:chatServer"]));
            }
        }
    }
}