using Uranium.Game.Battles;

namespace Uranium.Messages.Incoming.GameServer.Battle
{
    internal class GetAll : PacketIn
    {
        public override void Handle()
        {
            var user = Connection.User;
            if (!user.IsInBattle) return;

            var battleUser = user.BattleUser;
            if (battleUser.BattleTurnStage != BattleTurnStage.Started) return;

            var nopickup = (XElement.Attribute("p") != null);
            
            battleUser.BattleActionInAdd(new Game.Battles.BattleActions.GetAllAction() {nopickup = nopickup});
        }
    }
}