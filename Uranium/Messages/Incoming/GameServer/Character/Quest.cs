namespace Uranium.Messages.Incoming.GameServer.Character
{
    internal class Quest : PacketIn
    {
        public override void Handle()
        {
            var h = XElement.Attribute("h")?.Value;
            var id = XElement.Attribute("id")?.Value;
            var reset = XElement.Attribute("reset")?.Value;

            if (h != null)
            {
                Connection.SendData(new Outgoing.GameServer.Character.Quest());
            }
            else if (id != null)
            {
                var questId = int.Parse(id);

                Game.Quests.Quest quest = null;

                Connection.SendData(new Outgoing.GameServer.Character.Quest().AddQuest(quest));
            }
            else if (reset != null)
            {
                var questId = int.Parse(reset);

                Connection.SendData(new Outgoing.GameServer.Character.Quest().AddList());
            }
        }
    }
}