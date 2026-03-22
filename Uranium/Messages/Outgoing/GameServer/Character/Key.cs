using System.Xml.Linq;

namespace Uranium.Messages.Outgoing.GameServer.Character
{
    internal class Key : PacketOut
    {
        public Key() : base("KEY")
        {
        }

        public Key AddS(string s)
        {
            XElement.Add(new XAttribute("s", s));

            return this;
        }
    }
}