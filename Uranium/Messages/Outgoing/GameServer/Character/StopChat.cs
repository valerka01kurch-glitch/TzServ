namespace Uranium.Messages.Outgoing.GameServer.Character
{
    internal class StopChat : PacketOut
    {
        public StopChat() : base("STOPCHAT")
        {
        }
    }
}