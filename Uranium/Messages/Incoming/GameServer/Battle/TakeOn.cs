using System;
using Uranium.Game.Battles;

namespace Uranium.Messages.Incoming.GameServer.Battle
{
    internal class TakeOn : PacketIn
    {
        public override void Handle()
        {
            var user = Connection.User;
            if (!user.IsInBattle) return;

            var battleUser = Connection.User.BattleUser;
            if (battleUser.BattleTurnStage != BattleTurnStage.Started) return;
            
            long id = Convert.ToInt64(XElement.Attribute("id")?.Value);
            var slot = XElement.Attribute("slot")?.Value;

            battleUser.BattleActionInAdd(new Game.Battles.BattleActions.TakeOnAction() {id = id, slot = slot});
        }
    }
}