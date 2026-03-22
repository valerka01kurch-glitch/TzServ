using System;
using Uranium.Game.Battles;
using Uranium.Game.Battles.BattleActions;
using Uranium.Game.Users;

namespace Uranium.Messages.Incoming.GameServer.Battle
{
    internal class Bgo : PacketIn
    {
        public override void Handle()
        {
            var user = Connection.User;
            if (!user.IsInBattle) return;

            var battleUser = Connection.User.BattleUser;
            if (battleUser.BattleTurnStage != BattleTurnStage.Started) return;

            short to = Convert.ToInt16(XElement.Attribute("to")?.Value);
            var away = XElement.Attribute("away") != null;

            battleUser.BattleActionInAdd(new GoAction{To = to, Away = away});
        }
    }
}