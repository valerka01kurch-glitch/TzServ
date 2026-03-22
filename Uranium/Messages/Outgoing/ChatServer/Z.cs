using System.Xml.Linq;

namespace Uranium.Messages.Outgoing.ChatServer
{
    internal class Z : PacketOut
    {
        public Z() : base("Z")
        {
        }

        public Z AddT(string dt, string n, string login1, string login2, string param)
        {
            XElement.Add(new XAttribute("t", $"{dt}\t{n}\t{login1}\t{login2}\t{param}"));

            return this;
        }
    }
}