using Uranium.Game.Items;
using Uranium.Messages.Outgoing.ChatServer;
using Uranium.Net;

namespace Uranium.Messages.Incoming.ChatServer
{
    internal class Post : PacketIn
    {
        public override void Handle()
        {
            var t = XElement.Attribute("t")?.Value;

            if (t.StartsWith("//"))
            {
                var commands = t.Substring(2).Split(' ');

                switch (commands[0])
                {
                    case "add":
                        var itemDesignId = long.Parse(commands[1]);
                        ItemDesign x = ItemManager.ItemDesignGet(itemDesignId);
                        if (x != null)
                        {
                            Connection.User.ItemCreate(
                                x, true, true);
                        }

                        break;
                }
            }

            var packet = new S().AddT(Connection.User.Login, t, Connection.User.ChatColor, false, false);

            foreach (var connection in ConnectionManager.GetChatConnections())
                connection.SendData(packet);
        }
    }
}