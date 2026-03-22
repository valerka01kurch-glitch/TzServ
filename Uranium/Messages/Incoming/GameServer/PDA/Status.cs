namespace Uranium.Messages.Incoming.GameServer.PDA
{
    internal class Status : PacketIn
    {
        public override void Handle()
        {
            var list = XElement.Attribute("list")?.Value;
            var dealer = XElement.Attribute("dealer")?.Value;
            var police = XElement.Attribute("police")?.Value;
            var clan = XElement.Attribute("clan")?.Value;

            if (list == "1")
                Connection.SendData(new Outgoing.GameServer.Character.Status().AddList(Connection.User.List));
            else if (dealer == "1")
                Connection.SendData(new Outgoing.GameServer.Character.Status().AddDealer(""));
            else if (police == "1")
                Connection.SendData(new Outgoing.GameServer.Character.Status().AddPolice(""));
            else if (clan == "1")
                Connection.SendData(new Outgoing.GameServer.Character.Status().AddClan(""));
        }
    }
}