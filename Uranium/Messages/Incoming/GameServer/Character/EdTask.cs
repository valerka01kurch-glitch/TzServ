namespace Uranium.Messages.Incoming.GameServer.Character
{
    internal class EdTask : PacketIn
    {
        public override void Handle()
        {
            Connection.SendData(new Outgoing.GameServer.Character.EdTask().AddCd(0));
        }
    }
}