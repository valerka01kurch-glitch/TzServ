using Uranium.Game.Battles;

namespace Uranium.Messages.Incoming.GameServer.Battle
{
    internal class Bstart : PacketIn
    {
        public override void Handle()
        {
            var user = Connection.User;
            if (!user.IsInBattle) return;

            var battleUser = Connection.User.BattleUser;
            if (battleUser.BattleTurnStage != BattleTurnStage.Thinking) return;

            var turnStr = XElement.Attribute("turn")?.Value;
            var kStr = XElement.Attribute("k")?.Value;

            var turn = int.Parse(turnStr);

            if (Connection.User.Battle.Turn == turn)
            {
                battleUser.BattleTurnStage = BattleTurnStage.Started;
            }

            var k = (kStr == "1");
        }
    }
}