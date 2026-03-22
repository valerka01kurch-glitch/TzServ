using System;
using Uranium.Game.Battles;

namespace Uranium.Messages.Incoming.GameServer.Battle
{
    internal class Drop : PacketIn
    {
        public override void Handle()
        {
            var user = Connection.User;
            if (!user.IsInBattle) return;

            var battleUser = Connection.User.BattleUser;
            if (battleUser.BattleTurnStage != BattleTurnStage.Started) return;

            long id = Convert.ToInt64(XElement.Attribute("id")?.Value);
            int count = Convert.ToInt32(XElement.Attribute("count")?.Value);
            var pet = XElement.Attribute("pet")?.Value;
            
            battleUser.BattleActionInAdd(new Game.Battles.BattleActions.DropAction() {id=id, count=count});
        }
    }
}