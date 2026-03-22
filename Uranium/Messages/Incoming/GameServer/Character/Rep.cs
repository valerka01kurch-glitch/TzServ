namespace Uranium.Messages.Incoming.GameServer.Character
{
    internal class Rep : PacketIn
    {
        public override void Handle()
        {
            var user = Connection.User;

            Connection.SendData(new Outgoing.GameServer.Character.Rep().AddValue(user.Rep));
        }
    }
}