namespace Uranium.Messages.Outgoing.GameServer.Character
{
    internal class SpecialD : PacketOut
    {
        public SpecialD() : base("SPECIALD")
        {
        }

        public SpecialD AddItems()
        {
            //foreach add perks

            return this;
        }
    }
}