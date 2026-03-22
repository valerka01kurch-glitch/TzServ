using System;
using Uranium.Game.Battles;
using Uranium.Game.Users;

namespace Uranium.Messages.Incoming.GameServer.Battle
{
    internal class Turn : PacketIn
    {
        public override void Handle()
        {
            var user = Connection.User;
            if (!user.IsInBattle) return;

            var battleUser = Connection.User.BattleUser;
            if (battleUser.BattleTurnStage != BattleTurnStage.Started) return;

            short to = Convert.ToInt16(XElement.Attribute("to")?.Value);
            var pet = XElement.Attribute("pet")?.Value;

            battleUser.BattleActionInAdd(new Game.Battles.BattleActions.TurnAction() {To = to});
        }
    }
}