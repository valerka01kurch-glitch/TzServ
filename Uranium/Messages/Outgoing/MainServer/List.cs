using System.Xml.Linq;

namespace Uranium.Messages.Outgoing.MainServer
{
    internal class List : PacketOut
    {
        public List() : base("LIST")
        {
        }

        public List AddServer(string host)
        {
            XElement.Add(new XElement("S", new XAttribute("host", host)));

            return this;
        }
    }
}