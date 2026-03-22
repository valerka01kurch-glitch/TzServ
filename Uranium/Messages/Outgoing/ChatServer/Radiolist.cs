using System.Xml.Linq;

namespace Uranium.Messages.Outgoing.ChatServer
{
    internal class Radiolist : PacketOut
    {
        public Radiolist() : base("RADIOLIST")
        {
        }

        public Radiolist AddS()
        {
            XElement.Add(new XAttribute("s", "test"));

            return this;
        }
    }
}