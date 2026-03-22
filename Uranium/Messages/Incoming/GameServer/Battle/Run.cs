using System;
using Uranium.Game.Battles;
using Uranium.Game.Users;

namespace Uranium.Messages.Incoming.GameServer.Battle
{
    internal class Run : PacketIn
    {
        public override void Handle()
        {
            var user = Connection.User;
            if (!user.IsInBattle) return;

            var battleUser = Connection.User.BattleUser;
            if (battleUser.BattleTurnStage != BattleTurnStage.Started) return;

            int type = Convert.ToInt32(XElement.Attribute("type")?.Value);
            var pet = XElement.Attribute("pet")?.Value;
//1 2 3 5
            battleUser.BattleActionInAdd(new Game.Battles.BattleActions.RunAction() {Type = type});
        }
    }
}