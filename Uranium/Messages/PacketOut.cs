using System.Xml.Linq;

namespace Uranium.Messages
{
    public class PacketOut
    {
        public PacketOut(string name)
        {
            XElement = new XElement(name);
        }

        public XElement XElement { get; set; }
    }
}