using System.Xml.Linq;
using Uranium.Game.Enum;

namespace Uranium.Messages.Outgoing.GameServer.Character
{
    internal class Siluet : PacketOut
    {
        public Siluet() : base("SILUET")
        {
        }

        public Siluet AddCode(SiluetEnum code)
        {
            XElement.Add(new XAttribute("code", (int) code));

            return this;
        }
    }
}