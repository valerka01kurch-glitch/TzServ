using System.Xml.Linq;

namespace Uranium.Messages.Outgoing.GameServer.Character.Item
{
    internal class DelOne : PacketOut
    {
        public DelOne() : base("DEL_ONE")
        {
        }

        public DelOne AddId(int id)
        {
            XElement.Add(new XAttribute("id", id));

            return this;
        }
    }
}