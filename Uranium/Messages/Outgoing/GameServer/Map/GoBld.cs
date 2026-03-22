using System.Xml.Linq;
using Uranium.Game.Enum;
using Uranium.Game.Map;

namespace Uranium.Messages.Outgoing.GameServer.Map
{
    internal class GoBld : PacketOut
    {
        public GoBld() : base("GOBLD")
        {
        }

        public GoBld AddHz(BuildingEnum hz)
        {
            XElement.Add(new XAttribute("hz", (short) hz));

            return this;
        }

        public GoBld AddFunc(string func)
        {
            XElement.Add(new XAttribute("func", func));

            return this;
        }

        public GoBld AddOwner(bool owner)
        {
            XElement.Add(new XAttribute("owner", owner ? 1 : 0));

            return this;
        }
    }
}