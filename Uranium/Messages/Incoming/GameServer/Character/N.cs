namespace Uranium.Messages.Incoming.GameServer.Character
{
    internal class N : PacketIn
    {
        public override void Handle()
        {
            Connection.PongOk = true;
        }
    }
}