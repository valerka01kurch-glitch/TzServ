using System;
using Uranium.Game.Battles;
using Uranium.Game.Users;

namespace Uranium.Messages.Incoming.GameServer.Battle
{
    internal class Pickup : PacketIn
    {
        public override void Handle()
        {
            var user = Connection.User;
            if (!user.IsInBattle) return;

            var battleUser = Connection.User.BattleUser;
            if (battleUser.BattleTurnStage != BattleTurnStage.Started) return;

            long id = Convert.ToInt64(XElement.Attribute("id")?.Value);
            int count = Convert.ToInt32(XElement.Attribute("count")?.Value);
            var sStr = XElement.Attribute("s")?.Value;
            var nStr = XElement.Attribute("n")?.Value;
            var bxStr = XElement.Attribute("bx")?.Value;
            var byStr = XElement.Attribute("by")?.Value;
            var petStr = XElement.Attribute("pet")?.Value;
            

            battleUser.BattleActionInAdd(new Game.Battles.BattleActions.PickupAction() {id = id, count = count});
        }
    }
}