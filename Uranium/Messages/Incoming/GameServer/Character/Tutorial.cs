namespace Uranium.Messages.Incoming.GameServer.Character
{
    internal class Tutorial : PacketIn
    {
        public override void Handle()
        {
            var id = XElement.Attribute("id")?.Value;
            var act = XElement.Attribute("act")?.Value;
        }
    }
}