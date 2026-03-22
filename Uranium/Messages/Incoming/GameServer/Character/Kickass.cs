using Uranium.Game.Battles;

namespace Uranium.Messages.Incoming.GameServer.Character
{
    internal class Kickass : PacketIn
    {
        public override void Handle()
        {
            var test = XElement.Attribute("test")?.Value;
            var training = XElement.Attribute("training")?.Value;
            var login = XElement.Attribute("login")?.Value;

            if (test == "1")
            {
                Game.Battles.Battle battle = BattleManager.BattleCreate();

                battle.BattleUserAdd(Connection.User);
            }
            else if (test == "2")
            {
                Game.Battles.Battle battle = BattleManager.BattleGet(BattleManager.BattleGeneratorId - 1);

                battle.BattleUserAdd(Connection.User);
            }
        }
    }
}