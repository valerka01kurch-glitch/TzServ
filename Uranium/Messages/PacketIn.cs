using System.Xml.Linq;
using Uranium.Net;

namespace Uranium.Messages
{
    public class PacketIn
    {
        public XElement XElement { get; set; }
        public Connection Connection { get; set; }

        public PacketIn Load(Connection connection, XElement root)
        {
            Connection = connection;
            XElement = root;

            return this;
        }

        public virtual void Handle()
        {
        }
    }
}