using System.Xml.Linq;

namespace Uranium.Messages.Outgoing.GameServer.Character
{
    internal class Quest : PacketOut
    {
        public Quest() : base("QUEST")
        {
        }

        public Quest AddList()
        {
            return this;
        }

        public Quest AddQuest(Game.Quests.Quest quest)
        {
            XElement.Add(new XAttribute("id", quest.Id));

            return this;
        }
    }
}