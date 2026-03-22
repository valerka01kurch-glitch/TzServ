using System;
using System.Collections.Generic;
using Uranium.Game.Battles;
using Uranium.Game.Items;

namespace Uranium.Messages.Incoming.GameServer.Battle
{
    internal class Split : PacketIn
    {
        public override void Handle()
        {
            var user = Connection.User;
            if (!user.IsInBattle) return;

            var battleUser = Connection.User.BattleUser;
            if (battleUser.BattleTurnStage != BattleTurnStage.Started) return;

            long id = Convert.ToInt64(XElement.Attribute("id")?.Value);
            int count = Convert.ToInt32(XElement.Attribute("count")?.Value);

            battleUser.BattleActionInAdd(new Game.Battles.BattleActions.SplitAction() {id = id, count = count});
        }
    }
}