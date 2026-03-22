namespace Uranium.Messages.Incoming.GameServer.PDA
{
    internal class GetH : PacketIn
    {
        public override void Handle()
        {
            var date = XElement.Attribute("date")?.Value;
            var login = XElement.Attribute("login")?.Value;

                Connection.SendData(new Outgoing.GameServer.PDA.GetH());
        }
    }
}