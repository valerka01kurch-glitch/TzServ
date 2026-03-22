using Uranium.Game.Battles;
using Uranium.Game.Users;

namespace Uranium.Messages.Incoming.GameServer.Battle
{
    internal class Bpet : PacketIn
    {
        public override void Handle()
        {
            var user = Connection.User;
            if (!user.IsInBattle) return;

            var battleUser = Connection.User.BattleUser;
            if (battleUser.BattleTurnStage != BattleTurnStage.Started) return;
            
            var pet = XElement.Attribute("pet")?.Value;
            var auto = XElement.Attribute("auto")?.Value;

            battleUser.BattleActionInAdd(new Game.Battles.BattleActions.PetAction() {});
        }
    }
}