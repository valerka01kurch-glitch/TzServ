namespace Uranium.Messages.Outgoing.GameServer.Character
{
    internal class Relogin : PacketOut
    {
        public Relogin() : base("RELOGIN")
        {
        }
    }
}