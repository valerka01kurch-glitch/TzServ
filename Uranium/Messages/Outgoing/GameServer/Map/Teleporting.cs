namespace Uranium.Messages.Outgoing.GameServer.Map
{
    internal class Teleporting : PacketOut
    {
        public Teleporting() : base("TELEPORTING")
        {
        }
    }
}