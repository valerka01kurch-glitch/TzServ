using System;
using Uranium.Game.Battles;
using Uranium.Game.Users;

namespace Uranium.Messages.Incoming.GameServer.Battle
{
    internal class Unload : PacketIn
    {
        public override void Handle()
        {
            var user = Connection.User;
            if (!user.IsInBattle) return;

            var battleUser = Connection.User.BattleUser;
            if (battleUser.BattleTurnStage != BattleTurnStage.Started) return;

            long id1 = Convert.ToInt64(XElement.Attribute("id")?.Value);
            long id2 = Convert.ToInt64(XElement.Attribute("id2")?.Value);

            battleUser.BattleActionInAdd(new Game.Battles.BattleActions.UnloadAction() {id1 = id1, id2 = id2});
        }
    }
}