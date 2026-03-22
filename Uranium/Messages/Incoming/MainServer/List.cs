using Uranium.Messages.Outgoing.GameServer.Character;

namespace Uranium.Messages.Incoming.MainServer
{
    internal class List : PacketIn
    {
        public override void Handle()
        {
            var l = XElement.Attribute("l")?.Value;

            Connection.SendData(
                new Outgoing.MainServer.List().AddServer(Uranium.Configuration["serverSettings:gameServer"]));

            //Connection.ConnectionListener.DropConnection(Connection);
        }
    }
}