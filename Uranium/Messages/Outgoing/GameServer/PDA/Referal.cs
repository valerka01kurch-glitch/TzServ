using System.Xml.Linq;

namespace Uranium.Messages.Outgoing.GameServer.PDA
{
    internal class Referal : PacketOut
    {
        public Referal() : base("REFERAL")
        {
        }

        public Referal AddRefCode(string refCode)
        {
            XElement.Add(new XAttribute("ref_code", refCode));

            return this;
        }
    }
}