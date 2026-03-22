namespace Uranium.Messages.Incoming.GameServer.Character
{
    internal class Bg : PacketIn
    {
        public override void Handle()
        {
            var ask = XElement.Attribute("ask")?.Value;

            if (ask == "gather")
            {
                // input_mr_cost?
            }
        }
    }
}