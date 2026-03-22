namespace Uranium.Messages.Outgoing.GameServer.Character
{
    internal class Logout : PacketOut
    {
        public Logout() : base("LOGOUT")
        {
        }
    }
}