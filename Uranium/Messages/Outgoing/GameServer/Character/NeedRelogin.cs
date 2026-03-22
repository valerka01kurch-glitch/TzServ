namespace Uranium.Messages.Outgoing.GameServer.Character
{
    internal class NeedRelogin : PacketOut
    {
        public NeedRelogin() : base("NEEDRELOGIN")
        {
        }
    }
}