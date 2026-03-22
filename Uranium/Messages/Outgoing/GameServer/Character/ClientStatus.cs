using System.Xml.Linq;

namespace Uranium.Messages.Outgoing.GameServer.Character
{
    internal class ClientStatus : PacketOut
    {
        public ClientStatus() : base("CLIENT_STATUS")
        {
        }

        public ClientStatus AddVal(int val)
        {
            XElement.Add(new XAttribute("val", val));

            return this;
        }
    }
}