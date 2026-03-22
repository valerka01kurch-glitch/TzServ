namespace Uranium.Messages.Incoming.GameServer.Character
{
    internal class Action : PacketIn
    {
        public override void Handle()
        {
            var ask = XElement.Attribute("ask")?.Value;

            if (ask == "gather")
            {
                //TODO
                // input_mr_cost?
            }
        }
    }
}