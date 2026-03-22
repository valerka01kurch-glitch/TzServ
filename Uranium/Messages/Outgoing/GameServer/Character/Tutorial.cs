using System.Xml.Linq;

namespace Uranium.Messages.Outgoing.GameServer.Character
{
    internal class Tutorial : PacketOut
    {
        public Tutorial() : base("TUTORIAL")
        {
        }

        public Tutorial AddId(int id)
        {
            XElement.Add(new XAttribute("id", id));

            return this;
        }

        public Tutorial AddAct(int act)
        {
            XElement.Add(new XAttribute("act", act));

            return this;
        }
    }
}