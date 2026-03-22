namespace Uranium.Messages.Incoming.GameServer.PDA
{
    internal class Referal : PacketIn
    {
        public override void Handle()
        {
            var list = XElement.Attribute("list")?.Value;

            if (list == "1")
                Connection.SendData(new Outgoing.GameServer.PDA.Referal().AddRefCode(""));
        }
    }
}