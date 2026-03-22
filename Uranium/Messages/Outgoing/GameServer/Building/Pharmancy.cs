using System.Xml.Linq;
using Uranium.Game.Map.Data;

namespace Uranium.Messages.Outgoing.GameServer.Building
{
    internal class Pharmancy : PacketOut
    {
        public Pharmancy() : base("PH")
        {
        }

        public Pharmancy AddInfo(PharmancyData buildingData, int cash, bool owner)
        {
            if (owner)
            {
                XElement.Add(new XAttribute("cash", cash));
            }

            XElement.Add(new XAttribute("res", buildingData.res));

            return this;
        }

        public Pharmancy AddErr(int err)
        {
            XElement.Add(new XAttribute("err", err));

            return this;
        }

        public Pharmancy AddOk(int ok)
        {
            XElement.Add(new XAttribute("ok", ok));

            return this;
        }

        public Pharmancy AddCreate(int create)
        {
            XElement.Add(new XAttribute("create", create));

            return this;
        }

        public Pharmancy AddBox()
        {
            XElement.Add(new XAttribute("box", 1));

            return this;
        }
    }
}