using Uranium.Game.Enum;

namespace Uranium.Messages.Incoming.GameServer.Character.Money
{
    internal class Transfer : PacketIn
    {
        public override void Handle()
        {
            Connection.SendData(new Outgoing.GameServer.Character.Money.Transfer().AddErr(MoneyErr.Unavailable));
        }
    }
}