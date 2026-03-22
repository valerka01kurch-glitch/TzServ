using Uranium.Game.Battles;
using Uranium.Game.Users;

namespace Uranium.Messages.Incoming.GameServer.Battle
{
    internal class Rupor : PacketIn
    {
        public override void Handle()
        {
            var user = Connection.User;
            if (!user.IsInBattle) return;

            var battleUser = Connection.User.BattleUser;
            if (battleUser.BattleTurnStage != BattleTurnStage.Started) return;

            var txt = XElement.Attribute("txt")?.Value;

            battleUser.BattleActionInAdd(new Game.Battles.BattleActions.RuporAction() {Txt = txt});
        }
    }
}