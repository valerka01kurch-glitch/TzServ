namespace Uranium.Messages.Incoming.GameServer.PDA
{
    internal class Receipt : PacketIn
    {
        public override void Handle()
        {
            var list = XElement.Attribute("list")?.Value;
            var info = XElement.Attribute("info")?.Value;
            var read = XElement.Attribute("read")?.Value;
            var use = XElement.Attribute("use")?.Value;

            if (list == "1")
                Connection.SendData(new Outgoing.GameServer.PDA.Receipt().AddList(""));
            else if (info == "1")
                Connection.SendData(new Outgoing.GameServer.PDA.Receipt().AddInfo(0, ""));
            else if (read == "1")
                Connection.SendData(new Outgoing.GameServer.PDA.Receipt().AddRead(0));
            else if (use == "1")
                Connection.SendData(new Outgoing.GameServer.PDA.Receipt().AddUse(0));
        }
    }
}