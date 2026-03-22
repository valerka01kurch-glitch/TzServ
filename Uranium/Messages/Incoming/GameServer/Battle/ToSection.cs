using System;
using Uranium.Game.Battles;

namespace Uranium.Messages.Incoming.GameServer.Battle
{
    internal class ToSection : PacketIn
    {
        public override void Handle()
        {
            var user = Connection.User;
            if (!user.IsInBattle) return;

            var battleUser = Connection.User.BattleUser;
            if (battleUser.BattleTurnStage != BattleTurnStage.Started) return;

            long id = Convert.ToInt64(XElement.Attribute("id")?.Value);
            var section = XElement.Attribute("section")?.Value;
            double cost = Convert.ToDouble(XElement.Attribute("cost")?.Value);

            battleUser.BattleActionInAdd(new Game.Battles.BattleActions.ToSectionAction() {id = id, section = section, cost = cost});
        }
    }
}