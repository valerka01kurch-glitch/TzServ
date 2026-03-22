using System.Xml.Linq;
using Uranium.Game.Map.Data;

namespace Uranium.Messages.Outgoing.GameServer.Building
{
    internal class Refinery : PacketOut
    {
        public Refinery() : base("RF")
        {
        }

        public Refinery AddInfo(RefineryData buildingData, int cash, bool owner)
        {
            if (owner)
            {
                XElement.Add(new XAttribute("cash", cash));
            }
            XElement.Add(new XAttribute("cost", string.Join(',', buildingData.cost)));

            return this;
        }

        public Refinery AddOk()
        {
            XElement.Add(new XAttribute("ok", 1));

            return this;
        }

        public Refinery AddErr(int err)
        {
            XElement.Add(new XAttribute("err", err));

            return this;
        }
    }
}