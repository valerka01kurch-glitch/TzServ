using Uranium.Game.BattleGrounds;

namespace Uranium.Messages.Incoming.GameServer.PDA
{
    internal class Bgd : PacketIn
    {
        public override void Handle()
        {
            var a = XElement.Attribute("a")?.Value;
            int.TryParse(XElement.Attribute("id")?.Value, out var id);
            var type = XElement.Attribute("type")?.Value;
            var answer = XElement.Attribute("answer")?.Value;

            switch (a)
            {
                case "list":
                    var packet = new Outgoing.GameServer.PDA.Bgd();
                    packet.AddList(BattleGroundManager.BattleGrounds);
                    Connection.SendData(packet);
                    break;
                case "info":
                    break;
                case "stat":
                    break;
                case "apply":
                    break;
                case "confirm":
                    break;
                case "cancel":
                    break;
                case "leave":
                    break;
            }
        }
    }
}