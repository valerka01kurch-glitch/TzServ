using System;
using Uranium.Game.Battles;
using Uranium.Game.Users;

namespace Uranium.Messages.Incoming.GameServer.Battle
{
    internal class Nop : PacketIn
    {
        public override void Handle()
        {
            var user = Connection.User;
            if (!user.IsInBattle) return;

            var battleUser = Connection.User.BattleUser;
            if (battleUser.BattleTurnStage != BattleTurnStage.Started) return;

            int OD = Convert.ToInt32(XElement.Attribute("n")?.Value);
            var petStr = XElement.Attribute("pet")?.Value;

            battleUser.BattleActionInAdd(new Game.Battles.BattleActions.NopAction() {OD = OD});
            
        }
    }
}