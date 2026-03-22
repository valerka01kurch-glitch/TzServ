using System.Xml.Linq;

namespace Uranium.Messages.Outgoing.ChatServer
{
    internal class D : PacketOut
    {
        public D() : base("D")
        {
        }

        public D AddT(string login)
        {
            XElement.Add(new XAttribute("t", login));

            return this;
        }
    }
}