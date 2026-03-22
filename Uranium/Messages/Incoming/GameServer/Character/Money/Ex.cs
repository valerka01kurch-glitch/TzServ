using Uranium.Game.Enum;

namespace Uranium.Messages.Incoming.GameServer.Character.Money
{
    internal class Ex : PacketIn
    {
        public override void Handle()
        {
            Connection.SendData(new Outgoing.GameServer.Character.Money.Ex().AddErr(MoneyErr.Unavailable));
        }
    }
}