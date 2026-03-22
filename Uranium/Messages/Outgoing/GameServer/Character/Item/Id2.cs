using System.Xml.Linq;

namespace Uranium.Messages.Outgoing.GameServer.Character.Item
{
    internal class Id2 : PacketOut
    {
        public Id2() : base("ID2")
        {
        }

        public Id2 AddId(long id)
        {
            XElement.Add(new XAttribute("id", id));

            return this;
        }
    }
}