namespace Uranium.Messages.Outgoing.GameServer.Character
{
    internal class Special : PacketOut
    {
        public Special() : base("SPECIAL")
        {
        }

        public Special AddItems()
        {
            //foreach add perks

            return this;
        }
    }
}