using System.Collections.Generic;
using System.Linq;
using Uranium.Game.Users;
using Uranium.Messages.Outgoing.ChatServer;
using Uranium.Messages.Outgoing.GameServer.Map;

namespace Uranium.Game.Chat
{
    public class ChatRoom
    {
        public readonly string Name;
        private List<Users.User> Users { get; } = new List<Users.User>();

        public ChatRoom(string name)
        {
            Name = name;
        }

        public void AddToChatRoom(Users.User user)
        {
            user.ChatRoom = this;
            if (!Users.Contains(user))
                Users.Add(user);

            user.ChatConnection.SendData(new R().AddT(Name, Users));
            user.ChatConnection.SendData(new Bot().AddClear());

            foreach (User user1 in Users.Where(u=>u.Npc))
            {
                user.ChatConnection.SendData(new Bot().AddBot(user1));
            }

            var packet = new A().AddT(user);
            foreach (var user1 in Users)
                user1.ChatConnection.SendData(packet);
        }

        public void RemoveFromChatRoom(Users.User user)
        {
            user.ChatRoom = null;
            if (Users.Contains(user))
                Users.Remove(user);

            var packet = new D().AddT(user.Login);
            foreach (var user1 in Users)
                user1.ChatConnection.SendData(packet);

            if (Users.Count == 0)
                ChatManager.Unload(this);
        }
    }
}