using Uranium.Messages.Outgoing.GameServer.Character;

namespace Uranium.Messages.Incoming.GameServer.Character
{
    internal class AcceptLicense : PacketIn
    {
        public override void Handle()
        {
            var user = Connection.User;

            user.Fls += 262144;
            Connection.User.UpdateInDb("Fls", Connection.User.Fls);

            Connection.SendData(new MyParam().AddFls(Connection.User));
        }
    }
}