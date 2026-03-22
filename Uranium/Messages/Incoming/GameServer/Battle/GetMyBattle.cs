using Uranium.Game.Battles;
using Uranium.Messages.Outgoing.GameServer.Character;

namespace Uranium.Messages.Incoming.GameServer.Battle
{
    internal class GetMyBattle : PacketIn
    {
        public override void Handle()
        {
            var user = Connection.User;
            if (!user.IsInBattle) return;

            Connection.User.Battle.SendUserInfo(user);
            Connection.User.Battle.SendBattleInfo(user);
        }
    }
}