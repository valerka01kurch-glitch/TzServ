namespace Uranium.Messages.Outgoing.GameServer.Character
{
    internal class SpecialA : PacketOut
    {
        public SpecialA() : base("SPECIALA")
        {
        }

        public SpecialA AddItems()
        {
            //foreach add perks

            return this;
        }
    }
}